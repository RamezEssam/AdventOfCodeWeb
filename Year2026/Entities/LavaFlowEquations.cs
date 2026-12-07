using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace Year2026.Entities
{
    /// <summary>
    /// Part 2: treats the location descriptions as a system of linear equations and solves it exactly.
    /// Every line is one vector equation (x and y share the coefficients, so both are solved at once):
    /// <list type="bullet">
    ///   <item>"T is at x,y"           ⇒ T          = (x, y)</item>
    ///   <item>"T is dx,dy from F"     ⇒ T − F      = (dx, dy)</item>
    ///   <item>"T is between A and B"  ⇒ 2T − A − B = (0, 0)</item>
    /// </list>
    /// All lines are used, including repeated definitions of the same location. The system is reduced
    /// with fraction-free (integer) Gauss–Jordan elimination, so no precision is lost.
    /// </summary>
    internal class LavaFlowEquations
    {
        private static readonly Regex AtRegex =
            new(@"^(\w+)\s+is\s+at\s+([+-]?\d+),\s*([+-]?\d+)$", RegexOptions.Compiled);

        private static readonly Regex FromRegex =
            new(@"^(\w+)\s+is\s+([+-]?\d+),\s*([+-]?\d+)\s+from\s+(\w+)$", RegexOptions.Compiled);

        private static readonly Regex BetweenRegex =
            new(@"^(\w+)\s+is\s+between\s+(\w+)\s+and\s+(\w+)$", RegexOptions.Compiled);

        private readonly List<Equation> Equations = new();
        private readonly Dictionary<string, int> FirstAppearance = new();
        private readonly HashSet<string> Defined = new();

        public LavaFlowEquations(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
                ParseLine(line);
        }

        /// <summary>
        /// Solves the system for <paramref name="target"/>. The result is either its exact coordinate, or —
        /// when the input does not pin it down — an exact expression in the free (unconstrained) locations.
        /// </summary>
        public LocationSolution Solve(string target)
        {
            if (!FirstAppearance.ContainsKey(target))
                throw new KeyNotFoundException($"Location '{target}' does not appear in the input.");

            var pivots = new Dictionary<string, Equation>();   // pivot location -> its fully reduced row
            var contradictions = new List<string>();

            foreach (var source in Equations)
            {
                var equation = source.Clone();

                // Reduce the new equation by every existing pivot it mentions. Pivot rows only contain
                // non-pivot locations besides their pivot, so one pass is enough.
                foreach (var location in equation.Coefficients.Keys.ToList())
                    if (equation.Coefficients.ContainsKey(location) && pivots.TryGetValue(location, out var pivotRow))
                        equation.Eliminate(location, pivotRow);

                if (equation.Coefficients.Count == 0)
                {
                    if (!equation.RhsX.IsZero || !equation.RhsY.IsZero)
                        contradictions.Add(equation.Line);
                    continue;   // redundant (or contradictory): adds no information
                }

                // Prefer the target as pivot so it ends up expressed in the free locations, and leave
                // locations that are only ever mentioned (never defined) free where possible.
                var pivot = equation.Coefficients.Keys
                    .MinBy(l => (l != target, !Defined.Contains(l), FirstAppearance[l]))!;

                // Keep every row fully reduced by removing the new pivot from them.
                foreach (var row in pivots.Values)
                    if (row.Coefficients.ContainsKey(pivot))
                        row.Eliminate(pivot, equation);

                pivots[pivot] = equation;
            }

            if (!pivots.TryGetValue(target, out var targetRow))
                return new LocationSolution(target, null, [target], contradictions,
                    $"{target} is free: no equation constrains it once the others are solved.");

            // a·T + Σ c·F = (rx, ry)   ⇒   T = (rx/a, ry/a) − Σ (c/a)·F
            var a = targetRow.Coefficients[target];
            var free = targetRow.Coefficients.Keys.Where(l => l != target).OrderBy(l => l, StringComparer.Ordinal).ToList();

            if (free.Count == 0 && (targetRow.RhsX % a).IsZero && (targetRow.RhsY % a).IsZero)
            {
                var coordinate = new Coordinate((int)(targetRow.RhsX / a), (int)(targetRow.RhsY / a));
                return new LocationSolution(target, coordinate, [], contradictions,
                    $"{target} = ({coordinate.X}, {coordinate.Y})");
            }

            var description = new StringBuilder($"{target} = ({Fraction(targetRow.RhsX, a)}, {Fraction(targetRow.RhsY, a)})");
            foreach (var location in free)
            {
                var c = targetRow.Coefficients[location];
                var sign = c.Sign * a.Sign > 0 ? "-" : "+";   // the term is −(c/a)·F
                var magnitude = Fraction(BigInteger.Abs(c), BigInteger.Abs(a));
                description.Append($" {sign} {(magnitude == "1" ? "" : magnitude + "*")}{location}");
            }

            return new LocationSolution(target, null, free, contradictions, description.ToString());
        }

        private void ParseLine(string line)
        {
            Match match;
            var equation = new Equation(line);

            if ((match = AtRegex.Match(line)).Success)
            {
                equation.Add(Register(match.Groups[1].Value), 1);
                equation.RhsX = int.Parse(match.Groups[2].Value);
                equation.RhsY = int.Parse(match.Groups[3].Value);
            }
            else if ((match = FromRegex.Match(line)).Success)
            {
                equation.Add(Register(match.Groups[1].Value), 1);
                equation.Add(Register(match.Groups[4].Value), -1);
                equation.RhsX = int.Parse(match.Groups[2].Value);
                equation.RhsY = int.Parse(match.Groups[3].Value);
            }
            else if ((match = BetweenRegex.Match(line)).Success)
            {
                equation.Add(Register(match.Groups[1].Value), 2);
                equation.Add(Register(match.Groups[2].Value), -1);
                equation.Add(Register(match.Groups[3].Value), -1);
            }
            else
            {
                throw new FormatException($"Unrecognized location description: '{line}'");
            }

            Defined.Add(match.Groups[1].Value);
            equation.Normalize();
            Equations.Add(equation);
        }

        private string Register(string name)
        {
            FirstAppearance.TryAdd(name, FirstAppearance.Count);
            return name;
        }

        /// <summary>Formats numerator/denominator in lowest terms, e.g. 243141/16 or 7.</summary>
        private static string Fraction(BigInteger numerator, BigInteger denominator)
        {
            var g = BigInteger.GreatestCommonDivisor(numerator, denominator);
            if (g.IsZero) g = BigInteger.One;
            (numerator, denominator) = (numerator / g, denominator / g);
            if (denominator.Sign < 0)
                (numerator, denominator) = (-numerator, -denominator);
            return denominator.IsOne ? numerator.ToString() : $"{numerator}/{denominator}";
        }

        /// <summary>Sparse integer row: Σ coefficient·location = (RhsX, RhsY).</summary>
        private sealed class Equation(string line)
        {
            public string Line { get; } = line;
            public Dictionary<string, BigInteger> Coefficients { get; } = new();
            public BigInteger RhsX { get; set; }
            public BigInteger RhsY { get; set; }

            public Equation Clone()
            {
                var copy = new Equation(Line) { RhsX = RhsX, RhsY = RhsY };
                foreach (var (location, value) in Coefficients)
                    copy.Coefficients[location] = value;
                return copy;
            }

            public void Add(string location, BigInteger value)
            {
                var sum = Coefficients.GetValueOrDefault(location) + value;
                if (sum.IsZero) Coefficients.Remove(location);
                else Coefficients[location] = sum;
            }

            /// <summary>this = a·this − b·pivotRow, with a and b chosen so <paramref name="location"/> cancels.</summary>
            public void Eliminate(string location, Equation pivotRow)
            {
                var a = pivotRow.Coefficients[location];
                var b = Coefficients[location];
                var g = BigInteger.GreatestCommonDivisor(a, b);
                (a, b) = (a / g, b / g);

                foreach (var key in Coefficients.Keys.ToList())
                    Coefficients[key] *= a;
                RhsX *= a;
                RhsY *= a;

                foreach (var (key, value) in pivotRow.Coefficients)
                    Add(key, -b * value);
                RhsX -= b * pivotRow.RhsX;
                RhsY -= b * pivotRow.RhsY;

                Normalize();
            }

            /// <summary>Divides the row by the gcd of all its numbers and makes the first coefficient positive.</summary>
            public void Normalize()
            {
                var g = Coefficients.Values.Aggregate(BigInteger.GreatestCommonDivisor(RhsX, RhsY), BigInteger.GreatestCommonDivisor);
                if (g.IsZero)
                    return;
                if (Coefficients.Count > 0 && Coefficients.First().Value.Sign < 0)
                    g = -g;
                if (g.IsOne)
                    return;

                foreach (var key in Coefficients.Keys.ToList())
                    Coefficients[key] /= g;
                RhsX /= g;
                RhsY /= g;
            }
        }
    }

    /// <summary>
    /// Result of <see cref="LavaFlowEquations.Solve"/>: the exact coordinate when the input determines it
    /// (<see cref="Coordinate"/> is set), otherwise the free locations it depends on and an exact expression.
    /// </summary>
    internal sealed record LocationSolution(
        string Name,
        Coordinate? Coordinate,
        IReadOnlyList<string> FreeLocations,
        IReadOnlyList<string> Contradictions,
        string Description)
    {
        public bool IsDetermined => Coordinate is not null;

        public override string ToString() => Description;
    }
}
