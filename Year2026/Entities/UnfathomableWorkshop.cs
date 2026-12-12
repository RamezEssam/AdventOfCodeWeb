using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal class WorkShopRoom
    {
        // Door / side indices used for every 4x4 distance matrix.
        public const int North = 0;
        public const int East = 1;
        public const int South = 2;
        public const int West = 3;

        public const long Unreachable = long.MaxValue / 4;

        private readonly char RoomName;

        private readonly Dictionary<Coordinate, char> RecursiveDiagram = new();

        private readonly Dictionary<Coordinate, char> MundaneDiagram = new();

        public int RecursiveSize { get; private set; }

        public int MundaneSize { get; private set; }

        public char RoomAt(int x, int y) => RecursiveDiagram[new Coordinate(x, y)];

        public WorkShopRoom(char roomName, string[] schematic)
        {
            RoomName = roomName;

            if (schematic.Length != 2)
            {
                throw new ArgumentException("Invalid Room Schematic");
            }

            var recursive = schematic[0];
            var lines = recursive.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            for (int y = 0; y < lines.Length; ++y)
            {
                for (int x = 0; x < lines[0].Length; ++x) 
                {
                    RecursiveDiagram.Add(new Coordinate(x, y), lines[y][x]);
                }
            }
            RecursiveSize = lines.Length;

            var mundane = schematic[1];
            lines = mundane.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            for (int y = 0; y < lines.Length; ++y)
            {
                for (int x = 0; x < lines[0].Length; ++x)
                {
                    MundaneDiagram.Add(new Coordinate(x, y), lines[y][x]);
                }
            }
            MundaneSize = lines.Length;
        }

        /// <summary>
        /// Door-to-door shortest distances inside the mundane diagram (BFS from each door).
        /// Doors must sit in the middle of each wall so that neighbouring rooms line up.
        /// </summary>
        public long[,] MundaneDoorDistances()
        {
            var mid = MundaneSize / 2;
            var last = MundaneSize - 1;
            var doors = new Coordinate[4];
            doors[North] = new Coordinate(mid, 0);
            doors[East] = new Coordinate(last, mid);
            doors[South] = new Coordinate(mid, last);
            doors[West] = new Coordinate(0, mid);

            for (int side = 0; side < 4; ++side)
            {
                if (MundaneSize % 2 == 0 || MundaneDiagram[doors[side]] != '.')
                {
                    throw new ArgumentException($"Room \"{RoomName}\" has no doorway in the middle of every wall");
                }
            }

            var matrix = new long[4, 4];
            for (int from = 0; from < 4; ++from)
            {
                var distances = new Dictionary<Coordinate, long> { [doors[from]] = 0 };
                var queue = new Queue<Coordinate>();
                queue.Enqueue(doors[from]);
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var next in new[]
                    {
                        new Coordinate(current.X + 1, current.Y),
                        new Coordinate(current.X - 1, current.Y),
                        new Coordinate(current.X, current.Y + 1),
                        new Coordinate(current.X, current.Y - 1),
                    })
                    {
                        if (MundaneDiagram.TryGetValue(next, out var tile) && tile == '.' && !distances.ContainsKey(next))
                        {
                            distances[next] = distances[current] + 1;
                            queue.Enqueue(next);
                        }
                    }
                }

                for (int to = 0; to < 4; ++to)
                {
                    matrix[from, to] = distances.TryGetValue(doors[to], out var d) ? d : Unreachable;
                }
            }
            return matrix;
        }

        public void Print()
        {
            Console.WriteLine($"Room \"{RoomName}\":");
            Console.WriteLine();
            var minX = RecursiveDiagram.Keys.Min(c => c.X);
            var maxX = RecursiveDiagram.Keys.Max(c => c.X);
            var minY = RecursiveDiagram.Keys.Min(c => c.Y);
            var maxY = RecursiveDiagram.Keys.Max(c => c.Y);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var coord = new Coordinate(x, y);

                    Console.Write(
                        RecursiveDiagram.TryGetValue(coord, out var ch)
                            ? ch
                            : ' '
                    );
                }

                Console.WriteLine();
            }

            minX = MundaneDiagram.Keys.Min(c => c.X);
            maxX = MundaneDiagram.Keys.Max(c => c.X);
            minY = MundaneDiagram.Keys.Min(c => c.Y);
            maxY = MundaneDiagram.Keys.Max(c => c.Y);

            Console.WriteLine();

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var coord = new Coordinate(x, y);

                    Console.Write(
                        MundaneDiagram.TryGetValue(coord, out var ch)
                            ? ch
                            : ' '
                    );
                }

                Console.WriteLine();
            }


        }
    }

    internal class UnfathomableWorkshop
    {
        private readonly int NumRooms;

        private readonly Dictionary<char, WorkShopRoom> Rooms = new();

        public UnfathomableWorkshop(string input) 
        {
            var rooms = input.Split(["\r\n\r\n\r\n", "\n\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            NumRooms = rooms.Length;

            foreach (var room in rooms)
            {
                var parts = room.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (parts.Length != 3) 
                {
                    throw new ArgumentException("Invalid Room Schematic");
                }

                var firstQuote = parts[0].IndexOf('"');
                var secondQuote = parts[0].IndexOf('"', firstQuote+1);
                var roomName = parts[0].Substring(firstQuote+1, secondQuote - firstQuote - 1 );

                var workshop = new WorkShopRoom(roomName[0], parts.Skip(1).ToArray());

                Rooms.Add(roomName[0], workshop);
            }
        }

        // (room, level) -> 4x4 distances between the middle openings of the block's four sides.
        // Level 0 is a mundane room; level k is the room's recursive grid of level k-1 blocks.
        private readonly Dictionary<(char Room, int Level), long[,]> Summaries = new();

        /// <summary>
        /// Fewest steps from the leftmost to the rightmost column after starting with a
        /// recursive deployment of <paramref name="startRoom"/>, performing
        /// <paramref name="expansions"/> recursive expansions and deploying everything in mundane mode.
        /// </summary>
        public long ShortestCrossing(char startRoom = 'T', int expansions = 8)
        {
            var level = expansions + 1;
            var (adjacency, size) = BuildBlockGraph(startRoom, level);

            var sources = Enumerable.Range(0, size).Select(row => Node(row, 0, WorkShopRoom.West, size));
            var distances = Dijkstra(adjacency, sources);

            var best = Enumerable.Range(0, size)
                .Min(row => distances[Node(row, size - 1, WorkShopRoom.East, size)]);

            if (best >= WorkShopRoom.Unreachable)
            {
                throw new InvalidOperationException("The rightmost column cannot be reached");
            }
            return best;
        }

        private long[,] Summary(char room, int level)
        {
            if (Summaries.TryGetValue((room, level), out var cached))
            {
                return cached;
            }

            long[,] matrix;
            if (level == 0)
            {
                matrix = Rooms[room].MundaneDoorDistances();
            }
            else
            {
                var (adjacency, size) = BuildBlockGraph(room, level);
                var mid = size / 2;
                var outerDoors = new int[4];
                outerDoors[WorkShopRoom.North] = Node(0, mid, WorkShopRoom.North, size);
                outerDoors[WorkShopRoom.East] = Node(mid, size - 1, WorkShopRoom.East, size);
                outerDoors[WorkShopRoom.South] = Node(size - 1, mid, WorkShopRoom.South, size);
                outerDoors[WorkShopRoom.West] = Node(mid, 0, WorkShopRoom.West, size);

                matrix = new long[4, 4];
                for (int from = 0; from < 4; ++from)
                {
                    var distances = Dijkstra(adjacency, [outerDoors[from]]);
                    for (int to = 0; to < 4; ++to)
                    {
                        matrix[from, to] = distances[outerDoors[to]];
                    }
                }
            }

            Summaries[(room, level)] = matrix;
            return matrix;
        }

        private static int Node(int row, int column, int side, int size) => (row * size + column) * 4 + side;

        /// <summary>
        /// Graph of the four side doors of every sub-block in <paramref name="room"/>'s recursive grid:
        /// edges inside a sub-block come from its summary, and touching doors of neighbours are one step apart.
        /// </summary>
        private (List<(int To, long Cost)>[] Adjacency, int Size) BuildBlockGraph(char room, int level)
        {
            var workshopRoom = Rooms[room];
            var size = workshopRoom.RecursiveSize;
            var adjacency = new List<(int To, long Cost)>[size * size * 4];
            for (int i = 0; i < adjacency.Length; ++i)
            {
                adjacency[i] = new();
            }

            for (int row = 0; row < size; ++row)
            {
                for (int column = 0; column < size; ++column)
                {
                    var inner = Summary(workshopRoom.RoomAt(column, row), level - 1);
                    for (int from = 0; from < 4; ++from)
                    {
                        for (int to = 0; to < 4; ++to)
                        {
                            if (from != to && inner[from, to] < WorkShopRoom.Unreachable)
                            {
                                adjacency[Node(row, column, from, size)].Add((Node(row, column, to, size), inner[from, to]));
                            }
                        }
                    }

                    if (column + 1 < size)
                    {
                        var east = Node(row, column, WorkShopRoom.East, size);
                        var west = Node(row, column + 1, WorkShopRoom.West, size);
                        adjacency[east].Add((west, 1));
                        adjacency[west].Add((east, 1));
                    }
                    if (row + 1 < size)
                    {
                        var south = Node(row, column, WorkShopRoom.South, size);
                        var north = Node(row + 1, column, WorkShopRoom.North, size);
                        adjacency[south].Add((north, 1));
                        adjacency[north].Add((south, 1));
                    }
                }
            }
            return (adjacency, size);
        }

        private static long[] Dijkstra(List<(int To, long Cost)>[] adjacency, IEnumerable<int> sources)
        {
            var distances = Enumerable.Repeat(WorkShopRoom.Unreachable, adjacency.Length).ToArray();
            var queue = new PriorityQueue<int, long>();
            foreach (var source in sources)
            {
                distances[source] = 0;
                queue.Enqueue(source, 0);
            }

            while (queue.TryDequeue(out var node, out var distance))
            {
                if (distance > distances[node])
                {
                    continue;
                }
                foreach (var (to, cost) in adjacency[node])
                {
                    var candidate = distance + cost;
                    if (candidate < distances[to])
                    {
                        distances[to] = candidate;
                        queue.Enqueue(to, candidate);
                    }
                }
            }
            return distances;
        }

        public void Print()
        {
            foreach (var (k,room) in Rooms)
            {
                room.Print();
                Console.WriteLine();
            }
        }
    }
}
