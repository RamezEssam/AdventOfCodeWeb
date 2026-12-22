using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal enum PipeType
    {
        Vertical,
        Horizontal,
        NorthEast,
        NorthWest,
        SouthWest,
        SouthEast,
        Ground,
        StartPipe,
    }
    internal class PipeMaze
    {
        private Dictionary<(int X, int Y), PipeType> MazeMap = new();

        private static readonly (int dx, int dy)[] Directions =
            [
                (0, -1), // North
                (1, 0),  // East
                (0, 1),  // South
                (-1, 0)  // West
            ];

        public PipeMaze(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            for(int y = 0; y < lines.Length; ++y)
            {
                for(int x = 0; x < lines[y].Length; ++x)
                {
                    switch (lines[y][x])
                    {
                        case '|':
                            MazeMap.Add((x, y), PipeType.Vertical);
                            break;
                        case '-':
                            MazeMap.Add((x, y), PipeType.Horizontal);
                            break;
                        case 'L':
                            MazeMap.Add((x, y), PipeType.NorthEast);
                            break;
                        case 'J':
                            MazeMap.Add((x, y), PipeType.NorthWest);
                            break;
                        case '7':
                            MazeMap.Add((x, y), PipeType.SouthWest);
                            break;
                        case 'F':
                            MazeMap.Add((x, y), PipeType.SouthEast);
                            break;
                        case '.':
                            MazeMap.Add((x, y), PipeType.Ground);
                            break;
                        case 'S':
                            MazeMap.Add((x, y), PipeType.StartPipe);
                            break;
                        default:
                            throw new ArgumentException("Invalid input");
                    }
                }
            }
        }

        private static (int dx, int dy)[] GetConnections(PipeType pipe)
        {
            return pipe switch
            {
                PipeType.Vertical =>
                [
                    (0, -1), (0, 1)
                ],

                PipeType.Horizontal =>
                [
                    (1, 0), (-1, 0)
                ],

                PipeType.NorthEast =>
                [
                    (0, -1), (1, 0)
                ],

                PipeType.NorthWest =>
                [
                    (0, -1), (-1, 0)
                ],

                PipeType.SouthWest =>
                [
                    (0, 1), (-1, 0)
                ],

                PipeType.SouthEast =>
                [
                    (0, 1), (1, 0)
                ],

                PipeType.StartPipe =>
                [
                    (0, -1), 
                    (1, 0),  
                    (0, 1),  
                    (-1, 0)  
                ],

                _ => []
            };
        }

        private List<(int X, int Y)> GetNeighbors(int x, int y)
        {
            var neighbors = new List<(int X, int Y)>();

            if (!MazeMap.TryGetValue((x, y), out var pipe))
                return neighbors;

            foreach (var (dx, dy) in GetConnections(pipe))
            {
                var nx = x + dx;
                var ny = y + dy;

                if (!MazeMap.TryGetValue((nx, ny), out var neighborPipe))
                    continue;

                var neighborConnections = GetConnections(neighborPipe);

                if (neighborConnections.Contains((-dx, -dy)))
                {
                    neighbors.Add((nx, ny));
                }
            }

            return neighbors;
        }


        public long FurthestPoint()
        {
            var start = MazeMap.First(x => x.Value == PipeType.StartPipe);

            var queue = new Queue<((int X, int Y) Coord, long Distance)>();

            var visited = new HashSet<(int X, int Y)>();

            queue.Enqueue((start.Key, 0));
            visited.Add(start.Key);

            long maxDistance = 0;

            while (queue.Count > 0)
            {
                var curr = queue.Dequeue();

                maxDistance = Math.Max(maxDistance, curr.Distance);

                var neighbors = GetNeighbors(curr.Coord.X, curr.Coord.Y);

                foreach (var neighbor in neighbors)
                {
                    if (visited.Add(neighbor))
                    {
                        queue.Enqueue((neighbor, curr.Distance + 1));
                    }
                }
            }

            return maxDistance;
        }
    }
}
