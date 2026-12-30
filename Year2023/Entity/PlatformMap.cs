using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal enum GridObject
    {
        RoundedRock,
        CubedRock,
        EmpySpace

    }
    internal class MapGrid
    {
        private List<GridObject> Map = new();
        public int Width { get; private set; }
        public int Height { get; private set; }
        public MapGrid(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Height = lines.Length;
            Width = lines[0].Length;
            for (int y = 0; y < lines.Length; ++y)
            {
                for (int x = 0; x < lines[y].Length; ++x)
                {
                    var obj = lines[y][x];
                    switch (obj)
                    {
                        case 'O':
                            Map.Add(GridObject.RoundedRock);
                            break;
                        case '#':
                            Map.Add(GridObject.CubedRock);
                            break;
                        case '.':
                            Map.Add(GridObject.EmpySpace);
                            break;
                        default:
                            throw new ArgumentException($"Invalid Grid object: {obj}");
                    }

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
        public void Swap(int x1, int y1, int x2, int y2)
        {
            (this[x1, y1], this[x2, y2]) = (this[x2, y2], this[x1, y1]);
        }
    }
    internal class PlatformMap
    {
        private MapGrid Map;

        public PlatformMap(string input) 
        {
            Map = new MapGrid(input);
        }

        private void TiltBlocks()
        {
            for (int y = 1; y < Map.Height; ++y)
            {
                for (int x = 0; x < Map.Width; ++x)
                {
                    if (Map[x, y] != GridObject.RoundedRock)
                        continue;

                    int currentY = y;

                    while (currentY > 0 && Map[x, currentY - 1] == GridObject.EmpySpace)
                    {
                        Map.Swap(x, currentY, x, currentY - 1);
                        currentY--;
                    }
                }
            }
        }

        public long CountLoad()
        {
            long totalLoad = 0;
            TiltBlocks();
            for(int y = 0; y < Map.Height; ++y)
            {
                for(int x = 0;x < Map.Width; ++x)
                {
                    if (Map[x, y] == GridObject.RoundedRock) totalLoad += Map.Height - y;

                }
            }
            return totalLoad;
        }
    }
}
