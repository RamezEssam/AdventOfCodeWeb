

using System.Security.AccessControl;
using System.Text.RegularExpressions;

namespace Year2016.Entities
{
    public enum EquipmentType
    {
        Microchip,
        Generator
    };
    public record Equipment(EquipmentType Type, string Source);

    internal class IsolatedArea
    {
        private Dictionary<int, HashSet<Equipment>> Area = new Dictionary<int, HashSet<Equipment>>();

        private int EquipmentCount = 0;

        private int CurrentFloor = 1;

        private IsolatedArea(IsolatedArea other)
        {
            CurrentFloor = other.CurrentFloor;
            EquipmentCount = other.EquipmentCount;

            foreach (var floor in other.Area)
                Area.Add(floor.Key, new HashSet<Equipment>(floor.Value));
        }

        public IsolatedArea(string input) 
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Regex regex = new Regex(@"(\w+)-compatible microchip|(\w+) generator", RegexOptions.Compiled);

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                MatchCollection matches = regex.Matches(line);
                var equipments = new HashSet<Equipment>();

                foreach (Match match in matches)
                {

                    if (match.Groups[1].Success)
                    {
                        equipments.Add(new Equipment(EquipmentType.Microchip, match.Groups[1].Value));
                        EquipmentCount++;
                    }
                    if (match.Groups[2].Success)
                    {
                        equipments.Add(new Equipment(EquipmentType.Generator, match.Groups[2].Value));
                        EquipmentCount++;
                    }
                    
                }
                Area.Add(i + 1, equipments);
            }

        }

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(CurrentFloor);

            foreach (var floor in Area.OrderBy(x => x.Key))
            {
                hash.Add(floor.Key);

                int equipmentHash = 0;

                foreach (var equipment in floor.Value)
                    equipmentHash ^= equipment.GetHashCode();

                hash.Add(equipmentHash);
            }

            return hash.ToHashCode();
        }

        public bool Equals(IsolatedArea? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            if (CurrentFloor != other.CurrentFloor)
                return false;

            if (Area.Count != other.Area.Count)
                return false;

            foreach (var floor in Area)
            {
                if (!other.Area.TryGetValue(floor.Key, out var otherEquipments))
                    return false;

                if (!floor.Value.SetEquals(otherEquipments))
                    return false;
            }

            return true;
        }

        public override bool Equals(object? obj)
        {
            return obj is IsolatedArea other && Equals(other);
        }

        private bool IsValid()
        {
            foreach (var floor in Area.Values)
            {
                var generators = floor
                    .Where(e => e.Type == EquipmentType.Generator)
                    .ToHashSet();

                if (generators.Count == 0)
                    continue;

                foreach (var chip in floor.Where(e => e.Type == EquipmentType.Microchip))
                {
                    if (!generators.Contains(new Equipment(EquipmentType.Generator, chip.Source)))
                        return false;
                }
            }

            return true;
        }

        private List<List<Equipment>> GetPossibleMoves()
        {
            var items = Area[CurrentFloor].ToList();
            var moves = new List<List<Equipment>>();

            for (int i = 0; i < items.Count; i++)
            {
                moves.Add([items[i]]);

                for (int j = i + 1; j < items.Count; j++)
                {
                    moves.Add([items[i], items[j]]);
                }
            }

            return moves;
        }

        private IsolatedArea? Move(List<Equipment> items, int destination)
        {
            var next = new IsolatedArea(this);

            foreach (var item in items)
            {
                next.Area[CurrentFloor].Remove(item);
                next.Area[destination].Add(item);
            }

            next.CurrentFloor = destination;

            return next.IsValid() ? next : null;
        }

        private string GetCanonicalKey()
        {
            var pairs = new Dictionary<string, (int Chip, int Generator)>();

            foreach (var floor in Area)
            {
                foreach (var equipment in floor.Value)
                {
                    if (!pairs.ContainsKey(equipment.Source))
                        pairs[equipment.Source] = (-1, -1);

                    var pair = pairs[equipment.Source];

                    if (equipment.Type == EquipmentType.Microchip)
                        pair.Chip = floor.Key;
                    else
                        pair.Generator = floor.Key;

                    pairs[equipment.Source] = pair;
                }
            }

            var sortedPairs = pairs.Values
                .OrderBy(p => p.Chip)
                .ThenBy(p => p.Generator);

            return $"{CurrentFloor}|" +
                   string.Join("|", sortedPairs.Select(p => $"{p.Chip},{p.Generator}"));
        }

        public void AddEquipments(int floor, List<Equipment> equips)
        {
            if (Area.ContainsKey(floor)) 
            {
                Area[floor].UnionWith(equips);
            }
            EquipmentCount += equips.Count;
            
        }


        public int MoveEquipments()
        {
            HashSet<string> visited = new();
            var queue = new Queue<(IsolatedArea State, int Steps)>();

            queue.Enqueue((this, 0));
            visited.Add(GetCanonicalKey());

            while (queue.Count > 0)
            {
                var (state, steps) = queue.Dequeue();

                // Goal reached
                if (state.Area[4].Count == EquipmentCount)
                    return steps;

                // Possible elevator destinations
                var destinations = new List<int>();

                if (state.CurrentFloor < 4)
                    destinations.Add(state.CurrentFloor + 1);

                if (state.CurrentFloor > 1)
                    destinations.Add(state.CurrentFloor - 1);

                // Generate all possible cargo combinations
                var possibleMoves = state.GetPossibleMoves();

                foreach (var destination in destinations)
                {
                    foreach (var items in possibleMoves)
                    {
                        var next = state.Move(items, destination);

                        if (next == null)
                            continue;

                        var key = next.GetCanonicalKey();
                        if (visited.Add(key))
                            queue.Enqueue((next, steps + 1));
                    }
                }
            }

            return -1; // No solution
        }

    }
}
