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


        public long GetNumberOfSteps(string start, string end)
        {
            int index = 0;

            var currentNode = start;

            long steps = 0;

            while (true)
            {
                if (currentNode == end) return steps;

                char currentInstruction = Instructions[index];

                if (Map.TryGetValue(currentNode, out var nbrs))
                {
                    steps += 1;
                    currentNode = currentInstruction == 'R' ? nbrs.Right : nbrs.Left;
                }
                else
                {
                    throw new ArgumentException($"{currentNode} does not exist in the map.");
                }

                index = (index + 1) % Instructions.Count;
            }

            
        }

        public long GetNumberOfStepsParallel(string start, string end)
        {
            int index = 0;

            var currentNodes = Map.Keys.Where(x => x.EndsWith(start)).ToList();

            long steps = 0;

            while (true)
            {
                if (currentNodes.All(x => x.EndsWith(end))) return steps;

                char currentInstruction = Instructions[index];

                var nextNodes = new List<string>();
                foreach (var node in currentNodes)
                {
                    if (Map.TryGetValue(node, out var nbrs))
                    {
                        
                        var nextnode = currentInstruction == 'R' ? nbrs.Right : nbrs.Left;
                        nextNodes.Add(nextnode);
                    }
                    else
                    {
                        throw new ArgumentException($"{node} does not exist in the map.");
                    }
                }
                steps += 1;

                currentNodes = nextNodes;


                index = (index + 1) % Instructions.Count;
            }


        }
    }
}
