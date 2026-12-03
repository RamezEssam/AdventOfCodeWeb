using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal record struct SquareCoordinate(int X, int Y);

    internal class ForestSquare : IEquatable<ForestSquare>
    {

        private SquareCoordinate[] Coordinates { get; } = [];

        public ForestSquare(SquareCoordinate[] coords)
        {
            this.Coordinates = coords;
        }

        public override int GetHashCode()
        {
            int sum = 0;
            foreach (var c in Coordinates)
                sum = unchecked(sum + c.GetHashCode()); // commutative: array order doesn't matter

            return HashCode.Combine(sum, Coordinates.Length);
        }

        public override bool Equals(object? obj) => Equals(obj as ForestSquare);

        public bool Equals(ForestSquare? other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (other is null || Coordinates.Length != other.Coordinates.Length) return false;

            // Same coordinates with the same counts, in any order
            var counts = new Dictionary<SquareCoordinate, int>(Coordinates.Length);
            foreach (var c in Coordinates)
                counts[c] = counts.GetValueOrDefault(c) + 1;

            foreach (var c in other.Coordinates)
            {
                if (!counts.TryGetValue(c, out int n) || n == 0) return false;
                counts[c] = n - 1;
            }
            return true;
        }

        public static bool operator ==(ForestSquare? a, ForestSquare? b) => Equals(a, b);
        public static bool operator !=(ForestSquare? a, ForestSquare? b) => !Equals(a, b);
    }
    internal class ForestMap
    {
        private int Width { get; }
        private int Height { get; }
        private bool[,] Trees { get; set; }

        private static readonly (int sx, int sy)[] Directions = [(1, 1), (-1, 1), (1, -1), (-1, -1)];
        public ForestMap(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Width = lines[0].Length;
            Height = lines.Length;
            Trees = new bool[Width, Height];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Trees[x, y] = lines[y][x] == '#';
                }
            }
        }

        private bool IsTree(int x, int y) =>
            x >= 0 && y >= 0 && x < Width && y < Height && Trees[x, y];


        private List<ForestSquare> GetSquares(int x, int y, int size)
        {
            var squares = new List<ForestSquare>();

            foreach (var (sx, sy) in Directions)
            {
                int ox = x + sx * size;
                int oy = y + sy * size;

                if (IsTree(ox, y) && IsTree(x, oy) && IsTree(ox, oy))
                {
                    var square = new ForestSquare([
                        new SquareCoordinate(x, y),
                        new SquareCoordinate(ox, y),
                        new SquareCoordinate(x, oy),
                        new SquareCoordinate(ox, oy),
                    ]);
                    squares.Add(square);
                }
            }
            return squares;
        }

        public int CountGridAlignedSquares()
        {
            var squares = new HashSet<ForestSquare>();
            for(int y=0; y<Height; y++)
            {
                for (int x=0; x<Width; x++)
                {
                    if (IsTree(x, y))
                    {
                        for (int i = 1; i < Math.Min(Width, Height); i++)
                        {
                            squares.UnionWith(GetSquares(x, y, i));
                        }

                    }
                        
                }
            }
            return squares.Count;
        }



        public int CountSquares(bool includeGridAligned = true, bool includeTilted = true)
        {
            int count = 0;
            int max = Math.Max(Width, Height);

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (!IsTree(x, y)) continue;

                    for (int a = 1; a < max; a++)
                    {
                        for (int b = 0; b < max; b++)
                        {
                            bool tilted = b != 0;
                            if (tilted ? !includeTilted : !includeGridAligned) continue;

                            if (IsTree(x + a, y + b) &&
                                IsTree(x + a - b, y + b + a) &&
                                IsTree(x - b, y + a))
                            {
                                count++;
                            }
                        }
                    }
                }
            }
            return count;
        }

        public int CountNonGridAlignedSquares() => CountSquares(includeGridAligned: true);
    }
}
