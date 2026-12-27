using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal class ConditionRecords
    {
        private List<(string spring, int[] groups)> Records = new();

        public ConditionRecords(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
            {
                var parts = line.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var spring = parts[0];
                var groups = parts[1].Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x => int.Parse(x)).ToArray();
                Records.Add((spring, groups));
            }
        }

        private static long CountArrangements(string springs, int[] groups)
        {
            var memo = new Dictionary<(int I, int G), long>();
            return Count(0, 0);

            long Count(int i, int g)
            {
                if (i >= springs.Length)
                    return g == groups.Length ? 1 : 0;

                if (memo.TryGetValue((i, g), out var cached))
                    return cached;

                long result = 0;

                if (springs[i] != '#')
                    result += Count(i + 1, g);

                if (springs[i] != '.' && g < groups.Length)
                {
                    int end = i + groups[g];

                    if (end <= springs.Length
                        && !springs[i..end].Contains('.')
                        && (end == springs.Length || springs[end] != '#'))
                    {
                        result += Count(end + 1, g + 1);
                    }
                }

                return memo[(i, g)] = result;
            }
        }

        public long TotalUnfoldedArrangements()
        {
            long total = 0;
            foreach (var item in Records)
            {
                var unfoldedSprings = string.Join('?', Enumerable.Repeat(item.spring, 5));
                var unfoldedGroups = Enumerable.Repeat(item.groups, 5).SelectMany(x => x).ToArray();
                total += CountArrangements(unfoldedSprings, unfoldedGroups);
            }
            return total;

        }

        public long TotalArrangments()
        {
            return Records.Select(x => CountArrangements(x.spring, x.groups)).Sum();
        }

    }
}
