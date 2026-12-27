using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal enum EntityType
    {
        EmptySpace,
        Galaxy,
    }
    internal class GalaxyMap
    {
        private Dictionary<(long X, long Y), EntityType> Map = new();

        public GalaxyMap(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            for (int y = 0; y < lines.Length; ++y) 
            {
                for(int x = 0; x < lines[y].Length; ++x)
                {
                    switch (lines[y][x])
                    {
                        case '.':
                            Map.Add(((long)x, (long)y), EntityType.EmptySpace);
                            break;
                        case '#':
                            Map.Add(((long)x, (long)y), EntityType.Galaxy);
                            break;
                        default:
                            throw new ArgumentException($"Invalid Map entity: {lines[y][x]}");
                    }
                }
            }
        }

        private void ExpandMap(long factor = 1)
        {
            var galaxies = Map.Where(p => p.Value == EntityType.Galaxy).Select(p => p.Key).ToList();

            // Find the empty rows and columns once, instead of rescanning the map for every galaxy
            var emptyRows = Map.Keys.Select(p => p.Y).Distinct().Except(galaxies.Select(g => g.Y)).ToList();
            var emptyColumns = Map.Keys.Select(p => p.X).Distinct().Except(galaxies.Select(g => g.X)).ToList();

            var expandedMap = new Dictionary<(long X, long Y), EntityType>();
            foreach (var (x, y) in galaxies)
            {
                var countRowsBefore = emptyRows.Count(r => r < y);
                var countColumnsBefore = emptyColumns.Count(c => c < x);

                expandedMap.Add((x + countColumnsBefore * (factor - 1), y + countRowsBefore * (factor - 1)), EntityType.Galaxy);
            }
            Map = expandedMap;
        }

        private static long ManhattanDistance((long X, long Y) a, (long X, long Y) b)
        {
            return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        }
            

        public long SumShortestPaths(long factor=1)
        {
            ExpandMap(factor);
            long total = 0;
            var galaxies = Map.Select(x => x.Key).ToList();
            for (int i=0; i < galaxies.Count-1; ++i)
            {
                var galaxy = galaxies[i];
                for(int j = i+1; j < galaxies.Count; ++j)
                {
                    var otherGalaxy = galaxies[j];
                    total += ManhattanDistance(galaxy, otherGalaxy);
                }
            }
            return total;
        }
    }
}
