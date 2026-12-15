using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal record struct Race(long TotalTime, long RecordDistance);
    internal class RaceDocument
    {
        private List<Race> Races = new();


        private static readonly Regex DocumentRegex = new Regex(@"\w+:\s+((?:\d+\s*)+)", RegexOptions.Compiled);

        public RaceDocument(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (lines.Length < 2) throw new ArgumentException("Invalid input format");

            var timesMatch = DocumentRegex.Match(lines[0]);
            var distancesMatch = DocumentRegex.Match(lines[1]);

            var times = new List<long>();
            if (timesMatch.Success)
            {
                times = timesMatch.Groups[1].Value
                            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => long.Parse(x))
                            .ToList();

            }
            var distances = new List<long>();
            if (distancesMatch.Success)
            {
                distances = distancesMatch.Groups[1].Value
                                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => long.Parse(x))
                                .ToList();

            }

            for (int i = 0; i < Math.Min(times.Count, distances.Count); i++)
            {
                Races.Add(new Race(TotalTime: times[i], RecordDistance: distances[i]));
            }
        }

        public long GetWinningDistances()
        {
            long result = 1;
            foreach (var race in Races)
            {
                var x1 = (race.TotalTime - Math.Sqrt((race.TotalTime * race.TotalTime) - (4 * race.RecordDistance))) / 2;
                var x2 = (race.TotalTime + Math.Sqrt((race.TotalTime * race.TotalTime) - (4 * race.RecordDistance))) / 2;
                var winningWays = (long)Math.Ceiling(x2) - (long)Math.Floor(x1) - 1;
                result *= winningWays;
            }

            return result;
        }

        public long GetWinningDistance()
        {
            var race = new Race(TotalTime: long.Parse(string.Join("", Races.Select(x => x.TotalTime))), RecordDistance: long.Parse(string.Join("", Races.Select(x => x.RecordDistance))));

            var x1 = (race.TotalTime - Math.Sqrt((race.TotalTime * race.TotalTime) - (4 * race.RecordDistance))) / 2;
            var x2 = (race.TotalTime + Math.Sqrt((race.TotalTime * race.TotalTime) - (4 * race.RecordDistance))) / 2;
            var winningWays = (long)Math.Ceiling(x2) - (long)Math.Floor(x1) - 1;
            
            
            return winningWays;
            

        }


    }
}
