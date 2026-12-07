using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Year2026.Entities
{
    internal enum LocationType
    {
        Coordinate,      // X is at x,y
        RelativeFrom,    // X is +dx,-dy from Y
        RelativeBetween  // X is between Y and Z
    }

    /// <summary>Thrown when a location's coordinate can't be derived from any of its definitions.</summary>
    internal class UnresolvableLocationException(string message) : InvalidOperationException(message);

    internal class Location
    {
        public string Name { get; }

        // One slot per definition type. A later line of the same type overwrites its slot;
        // a line of a different type fills another slot, so a location can hold up to three definitions.

        // LocationType.Coordinate
        public Coordinate? AbsoluteCoordinate { get; private set; }

        // LocationType.RelativeFrom — self-referential: points at the shared instance in the registry.
        public Location? RelativeTo { get; private set; }
        public Coordinate? Offset { get; private set; }

        // LocationType.RelativeBetween
        public Location? BetweenLocation1 { get; private set; }
        public Location? BetweenLocation2 { get; private set; }

        private Coordinate? _resolved;     // cached result of GetCoordinate()
        private bool _resolving;           // cycle detection

        // Only LavaFlows creates locations, so every name maps to exactly one instance.
        internal Location(string name) => Name = name;

        public bool HasDefinition(LocationType type) => type switch
        {
            LocationType.Coordinate => AbsoluteCoordinate is not null,
            LocationType.RelativeFrom => RelativeTo is not null,
            LocationType.RelativeBetween => BetweenLocation1 is not null,
            _ => false
        };

        /// <summary>The definition types this location has, in resolution-priority order.</summary>
        public IReadOnlyList<LocationType> DefinitionTypes =>
            Enum.GetValues<LocationType>().Where(HasDefinition).ToList();

        public bool IsDefined => DefinitionTypes.Count > 0;

        // Define* methods replace the slot of their own type and leave the other slots untouched.
        // They're only called while LavaFlows parses its input, before anything is resolved, so
        // clearing this location's cache is enough (no dependent has cached a value yet).

        internal void DefineAt(Coordinate coordinate)
        {
            AbsoluteCoordinate = coordinate;
            _resolved = null;
        }

        internal void DefineRelativeFrom(Location relativeTo, Coordinate offset)
        {
            RelativeTo = relativeTo;
            Offset = offset;
            _resolved = null;
        }

        internal void DefineBetween(Location location1, Location location2)
        {
            BetweenLocation1 = location1;
            BetweenLocation2 = location2;
            _resolved = null;
        }

        /// <summary>
        /// Resolves the coordinate, trying definitions in order: Coordinate, RelativeFrom, RelativeBetween.
        /// If one definition hits an undefined location or a cycle, the next one is tried.
        /// </summary>
        public Coordinate GetCoordinate()
        {
            if (AbsoluteCoordinate is { } absolute)
                return absolute;

            if (_resolved is { } cached)
                return cached;

            if (_resolving)
                throw new UnresolvableLocationException($"Circular definition involving '{Name}'.");

            if (!IsDefined)
                throw new UnresolvableLocationException($"Location '{Name}' is referenced but never defined.");

            _resolving = true;
            try
            {
                var failures = new List<string>();

                if (RelativeTo is not null)
                {
                    try { return (_resolved = Add(RelativeTo.GetCoordinate(), Offset!.Value)).Value; }
                    catch (UnresolvableLocationException e) { failures.Add($"{LocationType.RelativeFrom}: {e.Message}"); }
                }

                if (BetweenLocation1 is not null)
                {
                    try { return (_resolved = Midpoint(BetweenLocation1.GetCoordinate(), BetweenLocation2!.GetCoordinate())).Value; }
                    catch (UnresolvableLocationException e) { failures.Add($"{LocationType.RelativeBetween}: {e.Message}"); }
                }

                throw new UnresolvableLocationException(
                    $"Location '{Name}' can't be resolved by any definition ({string.Join("; ", failures)}).");
            }
            finally
            {
                _resolving = false;
            }
        }

        private static Coordinate Add(Coordinate a, Coordinate b) => new(a.X + b.X, a.Y + b.Y);

        // NOTE: integer midpoint truncates toward zero when the sum is odd — adjust if the puzzle says otherwise.
        private static Coordinate Midpoint(Coordinate a, Coordinate b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

        public override string ToString() => Name;
    }

    internal class LavaFlows
    {
        private static readonly Regex CoordinateRegex =
            new(@"^(\w+)\s+is\s+at\s+([+-]?\d+),\s*([+-]?\d+)$", RegexOptions.Compiled);

        private static readonly Regex RelativeFromRegex =
            new(@"^(\w+)\s+is\s+([+-]?\d+),\s*([+-]?\d+)\s+from\s+(\w+)$", RegexOptions.Compiled);

        private static readonly Regex RelativeBetweenRegex =
            new(@"^(\w+)\s+is\s+between\s+(\w+)\s+and\s+(\w+)$", RegexOptions.Compiled);

        private readonly Dictionary<string, Location> LocationMap = new();

        public IReadOnlyDictionary<string, Location> Locations => LocationMap;

        public LavaFlows(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
                ParseLine(line);
        }

        public Location this[string name] => GetLocation(name);

        public Location GetLocation(string name) =>
            LocationMap.TryGetValue(name, out var location)
                ? location
                : throw new KeyNotFoundException($"Location '{name}' does not appear in the input.");

        public bool TryGetLocation(string name, [NotNullWhen(true)] out Location? location) =>
            LocationMap.TryGetValue(name, out location);

        public IEnumerable<Location> UndefinedLocations => LocationMap.Values.Where(l => !l.IsDefined);

        // The key to the self-reference: any mention of a name yields the one shared instance,
        // creating an empty placeholder if its definition hasn't been read yet.
        private Location GetOrCreate(string name)
        {
            if (!LocationMap.TryGetValue(name, out var location))
            {
                location = new Location(name);
                LocationMap[name] = location;
            }
            return location;
        }

        private void ParseLine(string line)
        {
            Match match;

            if ((match = CoordinateRegex.Match(line)).Success)
            {
                GetOrCreate(match.Groups[1].Value)
                    .DefineAt(ParseCoordinate(match.Groups[2].Value, match.Groups[3].Value));
            }
            else if ((match = RelativeFromRegex.Match(line)).Success)
            {
                GetOrCreate(match.Groups[1].Value)
                    .DefineRelativeFrom(GetOrCreate(match.Groups[4].Value), ParseCoordinate(match.Groups[2].Value, match.Groups[3].Value));
            }
            else if ((match = RelativeBetweenRegex.Match(line)).Success)
            {
                GetOrCreate(match.Groups[1].Value)
                    .DefineBetween(GetOrCreate(match.Groups[2].Value), GetOrCreate(match.Groups[3].Value));
            }
            else
            {
                throw new FormatException($"Unrecognized location description: '{line}'");
            }
        }

        private static Coordinate ParseCoordinate(string x, string y) => new(int.Parse(x), int.Parse(y));
    }
}
