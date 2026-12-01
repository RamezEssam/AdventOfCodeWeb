using AdventOfCodeCore;

namespace Year2026.Solvers
{
    public class Day01Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 1;

        public string SolvePart1(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return lines
                .Select(x => int.Parse(x))
                .GroupBy(x => x)
                .Select(x => (Key: x.Key, Count: x.Count()))
                .OrderByDescending(x => x.Count)
                .Take(3)
                .Aggregate(1, (total, x) => total * x.Key)
                .ToString();
        }

        public string SolvePart2(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return lines
                .Select(x => int.Parse(x))
                .GroupBy(x => x)
                .Select(x => (Key: x.Key, Count: x.Count()))
                .OrderBy(x => x.Count)
                .Take(3)
                .Aggregate(1, (total, x) => total * x.Key)
                .ToString();
        }
    }
}
