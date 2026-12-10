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

    /// <summary>
    /// Positions of all robots at one moment, stored sorted so that two states holding the
    /// same robots (in any order) compare and hash equal without extra allocations.
    /// </summary>
    internal sealed class RobotsState : IEquatable<RobotsState>
    {
        private readonly int _hash;

        public IReadOnlyList<Coordinate> Positions { get; }

        public RobotsState(IEnumerable<Coordinate> positions)
        {
            var sorted = positions.ToArray();
            Array.Sort(sorted, (a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
            Positions = sorted;

            var hash = new HashCode();
            foreach (var position in sorted)
            {
                hash.Add(position);
            }
            _hash = hash.ToHashCode();
        }

        public bool Equals(RobotsState? other)
        {
            if (other is null || _hash != other._hash || Positions.Count != other.Positions.Count)
                return false;

            for (int i = 0; i < Positions.Count; i++)
            {
                if (Positions[i] != other.Positions[i])
                    return false;
            }
            return true;
        }

        public override bool Equals(object? obj) => Equals(obj as RobotsState);

        public override int GetHashCode() => _hash;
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

        /// <summary>
        /// A* heuristic for simultaneous moves: the farthest any robot is from its nearest
        /// target. One move shifts every robot by at most one cell, so this never overestimates
        /// the remaining moves and changes by at most 1 per move (admissible and consistent).
        /// </summary>
        private int ManhattanDistance(RobotsState state, RobotsState targets)
        {
            var max = 0;
            foreach (var robot in state.Positions)
            {
                var nearest = int.MaxValue;
                foreach (var target in targets.Positions)
                {
                    nearest = Math.Min(nearest, ManhattanDistance(robot, target));
                }
                max = Math.Max(max, nearest);
            }
            return max;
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

        public long GetAllShortestPathsSimul()
        {
            var shelters = new RobotsState(_coordinates.Where(kvp => kvp.Value == RegionEntity.Shelter).Select(kvp => kvp.Key));
            var robots = new RobotsState(_coordinates.Where(kvp => kvp.Value == RegionEntity.Robot).Select(kvp => kvp.Key));

            return CalculateShortestPath(robots, shelters);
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

        /// <summary>
        /// Moves every robot one step in <paramref name="direction"/>; a robot whose target
        /// cell is a crystal or off the map stays where it is.
        /// </summary>
        private RobotsState Shift(RobotsState state, (int X, int Y) direction)
        {
            return new RobotsState(state.Positions.Select(position =>
            {
                var next = new Coordinate(position.X + direction.X, position.Y + direction.Y);
                return _coordinates.TryGetValue(next, out var entity) && entity != RegionEntity.Crystal
                    ? next
                    : position;
            }));
        }

        /// <summary>
        /// A* over joint robot states: fewest simultaneous moves to take the robots from
        /// <paramref name="start"/> to <paramref name="end"/>. Each move costs 1.
        /// </summary>
        public int CalculateShortestPath(RobotsState start, RobotsState end)
        {
            var gScore = new Dictionary<RobotsState, int> { [start] = 0 };
            var queue = new PriorityQueue<(RobotsState State, int G), (int fScore, int gScore)>();
            queue.Enqueue((start, 0), (ManhattanDistance(start, end), 0));

            while (queue.Count > 0)
            {
                var (current, g) = queue.Dequeue();
                if (g > gScore[current])
                {
                    continue; // Stale entry: a shorter route to this state was already found.
                }
                if (current.Equals(end))
                {
                    return g;
                }

                foreach (var direction in Directions)
                {
                    var next = Shift(current, direction);
                    var tentative = g + 1;
                    if (!gScore.TryGetValue(next, out var known) || tentative < known)
                    {
                        gScore[next] = tentative;
                        queue.Enqueue((next, tentative), (tentative + ManhattanDistance(next, end), tentative));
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

        /// <summary>
        /// Runs each region's joint-robot A* on its own thread-pool worker, then multiplies
        /// the results. Safe because a Region's search only reads its own grid and keeps all
        /// search state in locals.
        /// </summary>
        public long GetAllShortestPathsSimul()
        {
            var distances = new long[_regions.Count];
            Parallel.For(0, _regions.Count, i => distances[i] = _regions[i].GetAllShortestPathsSimul());

            long totalDistance = 1;
            foreach (var distance in distances)
            {
                totalDistance *= distance;
            }
            return totalDistance;
        }
    }
}
