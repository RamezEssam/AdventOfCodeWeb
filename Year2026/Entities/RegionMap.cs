using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal enum RegionEntity
    {
        Path = '.',
        Crystal = '#',
        Shelter = 'S',
        Robot = '@'
    }
    internal class Region 
    {
        private static readonly List<(int X, int Y)> Directions = new()
        {
            (0, -1), // Up
            (0, 1),  // Down
            (-1, 0), // Left
            (1, 0)   // Right
        };
        public int Height { get; private set; }

        public int Width { get; private set; }

        private Dictionary<Coordinate, RegionEntity> _coordinates = new();

        public Region(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Height = lines.Length;
            Width = lines[0].Length;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    var c = lines[y][x];
                    if (!_coordinates.ContainsKey(new Coordinate(x, y)))
                    {
                        _coordinates[new Coordinate(x, y)] = (RegionEntity)c;
                    }
                }
            }
        }

        private int ManhattanDistance(Coordinate a, Coordinate b)
        {
            return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        }


        public long GetAllShortestPaths()
        {
            var shelterCoordinates = _coordinates.Where(kvp => kvp.Value == RegionEntity.Shelter).Select(kvp => kvp.Key).ToList();
            var robotCoordinates = _coordinates.Where(kvp => kvp.Value == RegionEntity.Robot).Select(kvp => kvp.Key).ToList();
            long totalDistance = 0;
            foreach (var robot in robotCoordinates)
            {
                int minDistance = int.MaxValue;
                foreach (var shelter in shelterCoordinates)
                {
                    int distance = CalculateShortestPath(robot, shelter);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                    }
                }
                totalDistance += minDistance;
            }
            return totalDistance;
        }

        public int CalculateShortestPath(Coordinate start, Coordinate end)
        {
            PriorityQueue<Coordinate, (int fScore, int gScore)> queue = new();

            queue.Enqueue(start, (ManhattanDistance(start, end), 0));
            var cameFrom = new Dictionary<Coordinate, int>();

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current.Equals(end))
                {
                    return cameFrom[current];
                }
                foreach (var direction in Directions)
                {
                    var neighbor = new Coordinate(current.X + direction.X, current.Y + direction.Y);
                    if (_coordinates.TryGetValue(neighbor, out var entity) && entity != RegionEntity.Crystal)
                    {
                        int tentativeGScore = cameFrom.GetValueOrDefault(current, 0) + 1;
                        if (!cameFrom.ContainsKey(neighbor) || tentativeGScore < cameFrom[neighbor])
                        {
                            cameFrom[neighbor] = tentativeGScore;
                            int fScore = tentativeGScore + ManhattanDistance(neighbor, end);
                            queue.Enqueue(neighbor, (fScore, tentativeGScore));
                        }
                    }
                }
            }
            return int.MaxValue; // No path found
        }
    }
    internal class RegionMap
    {
        public int MapCount { get; private set; }

        private List<Region> _regions = new List<Region>();

        public RegionMap(string input)
        {
            var regions = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            MapCount = regions.Length;

            foreach (var region in regions)
            {
                _regions.Add(new Region(region));
            }


        }

        public long GetAllShortestPaths()
        {
            long totalDistance = 1;
            foreach (var region in _regions)
            {
                totalDistance *= region.GetAllShortestPaths();
            }
            return totalDistance;
        }
    }
}
