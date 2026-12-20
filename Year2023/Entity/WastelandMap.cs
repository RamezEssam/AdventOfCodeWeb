using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal class WastelandMap
    {

        private Dictionary<string, (string Left, string Right)> Map = new();

        private List<char> Instructions = new List<char>();

        private static readonly Regex MapRegex = new Regex(@"(\w+)\s+=\s+\((\w+),\s+(\w+)\)", RegexOptions.Compiled);

        public WastelandMap(string input) 
        {
            var parts = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length < 2) 
            {
                throw new ArgumentException("Invalid input format");
            }

            Instructions = parts[0].ToList();

            var lines = parts[1].Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var line in lines) 
            {
                var lineMatch = MapRegex.Match(line);
                if (lineMatch.Success) 
                {
                    if (!Map.TryAdd(lineMatch.Groups[1].Value, (lineMatch.Groups[2].Value, lineMatch.Groups[3].Value)))
                    {
                        throw new ArgumentException("source is already present in map");
                    }
                }
            }
            
        }



        private long GetNumberOfSteps(string start, Func<string, bool> endFilter)
        {
            if (!Map.ContainsKey(start))
                throw new ArgumentException($"Start node '{start}' does not exist in the map.");

            var currentNode = start;
            long steps = 0;
            int index = 0;

            while (!endFilter(currentNode))
            {
                if (!Map.TryGetValue(currentNode, out var nbrs))
                    throw new InvalidOperationException($"Node '{currentNode}' does not exist in the map.");

                currentNode = Instructions[index] == 'R' ? nbrs.Right : nbrs.Left;
                steps++;
                index = (index + 1) % Instructions.Count;
            }
            return steps;
        }

        public long GetNumberOfSteps(string start, string end)
            => GetNumberOfSteps(start, n => n == end);

        public long GetGhostSteps(char start, char end)
            => Map.Keys.Where(n => n.EndsWith(start))
                       .Select(s => GetNumberOfSteps(s, n => n.EndsWith(end)))
                       .Aggregate(Lcm);

        private static long Gcd(long a, long b) => b == 0 ? a : Gcd(b, a % b);
        private static long Lcm(long a, long b) => a / Gcd(a, b) * b;


    }
}
