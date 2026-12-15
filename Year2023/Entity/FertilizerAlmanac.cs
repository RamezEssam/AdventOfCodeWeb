using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal record struct Range(long Start, long Length);
    internal class FertilizerAlmanac
    {
        private List<long> Seeds = new();

        private static readonly Regex MapRegex = new Regex(@"\w+-to-(\w+)\s+map", RegexOptions.Compiled);

        private Dictionary<string, List<(Range Source, Range Target)>> Mapping = new();

        public FertilizerAlmanac(string input)
        {
            var parts = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length < 8) throw new ArgumentException("Invalid puzzle input");

            Seeds = parts[0].Split(": ")[1].Split(" ").Select(x => long.Parse(x)).ToList();

            foreach (var part in parts.Skip(1))
            {
                var lines = part.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var title = MapRegex.Match(lines[0]);
                if (title.Success)
                {
                    var key = title.Groups[1].Value;

                    var ranges = new List<(Range Source, Range Target)>();
                    foreach(var line in lines.Skip(1))
                    {
                        var rangeParts = line.Split(" ").Select(x => long.Parse(x)).ToList();

                        if (rangeParts.Count < 3) throw new ArgumentException("Invalid puzzle input");

                        var targetRange = new Range(Start: rangeParts[0], Length: rangeParts[2]);
                        var sourceRange = new Range(Start: rangeParts[1], Length: rangeParts[2]);
                        ranges.Add((sourceRange, targetRange));
                    }
                    if(!Mapping.TryAdd(key, ranges))
                    {
                        throw new ArgumentException("Duplciate range");
                    }
                }
            }
        }

        public long FindLowestLocation()
        {
            var minLocation = long.MaxValue;
            string[] path = { "soil", "fertilizer", "water", "light", "temperature", "humidity", "location" };

            foreach (var seed in Seeds)
            {
                var start = seed;
                foreach (var stop in path)
                {
                    if(!Mapping.TryGetValue(stop, out var ranges))
                    {
                        throw new ArgumentException($"{stop} range not found");
                    }else
                    {
                        foreach (var range in ranges)
                        {
                            if (start >= range.Source.Start && start <= range.Source.Start + range.Source.Length - 1)
                            {
                                start = range.Target.Start + (start - range.Source.Start);
                                break;
                            }
                        }
                    }
                }
                if (start < minLocation) minLocation = start;
            }

            return minLocation;
        }
    }
}
