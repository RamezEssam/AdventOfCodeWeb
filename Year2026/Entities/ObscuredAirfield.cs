using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{

    internal record struct Coordinate(int X, int Y);
    internal class ObscuredAirfield
    {


        private readonly Dictionary<int, HashSet<int>> AdjacencyMatrix = new();

        private readonly Dictionary<int, Coordinate> KnownCoordinates = new();

        public ObscuredAirfield(string input)
        {
            KnownCoordinates.Add(1, new Coordinate(47, 30));
            KnownCoordinates.Add(2, new Coordinate(29, 59));
            KnownCoordinates.Add(3, new Coordinate(56, 35));


            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach(var line in lines)
            {
                var parts = line.Split("-", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var key = int.Parse(parts[0]);
                var values = parts[1].Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToHashSet();

                if (AdjacencyMatrix.TryGetValue(key, out var set))
                {
                    set.UnionWith(values);
                }
                else
                {
                    AdjacencyMatrix[key] = values;
                }

                foreach (var value in values)
                {
                    if (AdjacencyMatrix.TryGetValue(value, out var set2))
                    {
                        set2.Add(key);
                    }
                    else
                    {
                        AdjacencyMatrix[value] = new HashSet<int> { key };
                    }
                }
            }
        }

        private void RemoveLinks (int node, Dictionary<int, HashSet<int>> adjacencyMatrix)
        {
            if (adjacencyMatrix.TryGetValue(node, out var neighbors))
            {
                foreach (var neighbor in neighbors)
                {
                    if (adjacencyMatrix.TryGetValue(neighbor, out var neighborSet))
                    {
                        neighborSet.Remove(node);
                    }
                }
                adjacencyMatrix.Remove(node);
            }
        }



        public int GetMiddleLight()
        {

            var AdjaceneyCopy = AdjacencyMatrix.ToDictionary(x => x.Key, x => new HashSet<int>(x.Value));
            while (true)
            {
                var toRemove = AdjaceneyCopy.Select(x => new { Node = x.Key, Degree = x.Value.Count })
                                              .Where(x => x.Degree < 4)
                                              .Select(x => x.Node)
                                              .ToList();

                if (toRemove.Count == 1) break; // Center Node found

                foreach (var item in toRemove)
                {
                    RemoveLinks(item, AdjaceneyCopy);
                }

            }

            return AdjaceneyCopy.Keys.FirstOrDefault();
        }


        public Coordinate GetCoordinate(int id)
        {
            if (KnownCoordinates.TryGetValue(id, out var knownCoordinate))
            {
                return knownCoordinate;
            }

            // Step 1: build our own frame.
            // A corner (2 neighbours) is (0,0); its two neighbours start the bottom row and the left column.
            var corner = AdjacencyMatrix.First(x => x.Value.Count == 2).Key;
            var startNeighbors = AdjacencyMatrix[corner].ToArray();

            // Walk both edges from the corner to the next corner. Edge nodes have fewer than
            // 4 neighbours, so the way forward is the one edge neighbour we didn't come from.
            var edges = new List<int>[2];
            for (var e = 0; e < 2; e++)
            {
                var path = new List<int> { corner };
                var previous = corner;
                var current = startNeighbors[e];
                while (true)
                {
                    path.Add(current);
                    if (AdjacencyMatrix[current].Count == 2) break; // reached the next corner

                    var next = AdjacencyMatrix[current].Single(n => n != previous && AdjacencyMatrix[n].Count < 4);
                    previous = current;
                    current = next;
                }
                edges[e] = path;
            }

            var size = edges[0].Count;
            var grid = new int[size, size];
            for (var i = 0; i < size; i++)
            {
                grid[i, 0] = edges[0][i];
                grid[0, i] = edges[1][i];
            }

            // Fill the inside by completing squares:
            // (x,y) is the common neighbour of (x-1,y) and (x,y-1) that isn't (x-1,y-1).
            for (var y = 1; y < size; y++)
            {
                for (var x = 1; x < size; x++)
                {
                    grid[x, y] = AdjacencyMatrix[grid[x - 1, y]]
                        .Intersect(AdjacencyMatrix[grid[x, y - 1]])
                        .Single(n => n != grid[x - 1, y - 1]);
                }
            }

            var local = new Dictionary<int, Coordinate>();
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    local[grid[x, y]] = new Coordinate(x, y);
                }
            }

            // Step 2: line our frame up with the real one.
            // Try the 8 rotations/flips of a square: (x, y) -> (a*x + b*y, c*x + d*y).
            // The first known point fixes the offset; the orientation is right if the
            // other known points then land on their real coordinates too.
            int[][] orientations =
            [
                [1, 0, 0, 1],    // as is
                [0, -1, 1, 0],   // rotate 90
                [-1, 0, 0, -1],  // rotate 180
                [0, 1, -1, 0],   // rotate 270
                [1, 0, 0, -1],   // flip vertically
                [-1, 0, 0, 1],   // flip horizontally
                [0, 1, 1, 0],    // flip across y = x
                [0, -1, -1, 0],  // flip across y = -x
            ];

            var (anchorId, anchor) = KnownCoordinates.First();
            foreach (var o in orientations)
            {
                Func<Coordinate, Coordinate> rotate = c => new Coordinate(o[0] * c.X + o[1] * c.Y, o[2] * c.X + o[3] * c.Y);

                var rotatedAnchor = rotate(local[anchorId]);
                var offsetX = anchor.X - rotatedAnchor.X;
                var offsetY = anchor.Y - rotatedAnchor.Y;

                var fitsAll = KnownCoordinates.All(k =>
                {
                    var p = rotate(local[k.Key]);
                    return p.X + offsetX == k.Value.X && p.Y + offsetY == k.Value.Y;
                });

                if (fitsAll)
                {
                    // Step 3: map the requested node into the real frame.
                    var p = rotate(local[id]);
                    return new Coordinate(p.X + offsetX, p.Y + offsetY);
                }
            }

            throw new InvalidOperationException("The known coordinates don't fit the grid in any orientation.");
        }


    }
}
