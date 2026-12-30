
using System;
using System.Collections.Generic;
using System.Linq;

namespace Year2023.Entity
{
    internal enum GridObject
    {
        RoundedRock,
        CubedRock,
        EmptySpace
    }

    internal enum Direction
    {
        North,
        West,
        South,
        East
    }

    internal class MapGrid
    {
        private readonly List<GridObject> Map = new();

        public int Width { get; private set; }
        public int Height { get; private set; }

        public MapGrid(string input)
        {
            var lines = input.Split(
                ["\r\n", "\n"],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries
            );

            if (lines.Length == 0)
                throw new ArgumentException("Map cannot be empty.");

            Height = lines.Length;
            Width = lines[0].Length;

            if (Width == 0 || lines.Any(line => line.Length != Width))
                throw new ArgumentException("Map must be rectangular.");

            foreach (var line in lines)
            {
                foreach (char obj in line)
                {
                    Map.Add(obj switch
                    {
                        'O' => GridObject.RoundedRock,
                        '#' => GridObject.CubedRock,
                        '.' => GridObject.EmptySpace,
                        _ => throw new ArgumentException(
                            $"Invalid Grid object: {obj}")
                    });
                }
            }
        }

        public GridObject this[int x, int y]
        {
            get
            {
                if (x < 0 || x >= Width || y < 0 || y >= Height)
                    throw new IndexOutOfRangeException();

                return Map[y * Width + x];
            }
            set
            {
                if (x < 0 || x >= Width || y < 0 || y >= Height)
                    throw new IndexOutOfRangeException();

                Map[y * Width + x] = value;
            }
        }

        public string GetState()
        {
            return new string(
                Map.Select(c => (char)('0' + (int)c)).ToArray()
            );
        }
    }

    internal class PlatformMap
    {
        private readonly MapGrid Map;

        public PlatformMap(string input)
        {
            Map = new MapGrid(input);
        }

        private void TiltBlocks(Direction direction)
        {
            bool vertical = direction is
                Direction.North or Direction.South;

            bool towardStart = direction is
                Direction.North or Direction.West;

            int lineCount = vertical ? Map.Width : Map.Height;
            int lineLength = vertical ? Map.Height : Map.Width;

            int step = towardStart ? 1 : -1;

            for (int line = 0; line < lineCount; ++line)
            {
                int target = towardStart ? 0 : lineLength - 1;

                for (
                    int position = target;
                    position >= 0 && position < lineLength;
                    position += step
                )
                {
                    int x = vertical ? line : position;
                    int y = vertical ? position : line;

                    switch (Map[x, y])
                    {
                        case GridObject.CubedRock:
                            // Next available position is
                            // immediately after this obstacle.
                            target = position + step;
                            break;

                        case GridObject.RoundedRock:
                            if (position != target)
                            {
                                int targetX = vertical ? line : target;
                                int targetY = vertical ? target : line;

                                Map[targetX, targetY] =
                                    GridObject.RoundedRock;

                                Map[x, y] = GridObject.EmptySpace;
                            }

                            target += step;
                            break;
                    }
                }
            }
        }

        private void RunCycle()
        {
            TiltBlocks(Direction.North);
            TiltBlocks(Direction.West);
            TiltBlocks(Direction.South);
            TiltBlocks(Direction.East);
        }

        private long CalculateLoad()
        {
            long totalLoad = 0;

            for (int y = 0; y < Map.Height; ++y)
            {
                for (int x = 0; x < Map.Width; ++x)
                {
                    if (Map[x, y] == GridObject.RoundedRock)
                        totalLoad += Map.Height - y;
                }
            }

            return totalLoad;
        }

        public long CountLoad()
        {
            TiltBlocks(Direction.North);
            return CalculateLoad();
        }

        public long CountLoadCycled()
        {
            const long totalCycles = 1_000_000_000;

            var seen = new Dictionary<string, long>();

            long cycle = 0;

            while (cycle < totalCycles)
            {
                string state = Map.GetState();

                if (seen.TryGetValue(state, out long previousCycle))
                {
                    long cycleLength = cycle - previousCycle;

                    long remaining =
                        (totalCycles - cycle) % cycleLength;

                    for (long i = 0; i < remaining; ++i)
                        RunCycle();

                    break;
                }

                seen[state] = cycle;

                RunCycle();
                cycle++;
            }

            return CalculateLoad();
        }
    }
}
