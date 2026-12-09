using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal enum BoardTileDirection
    {
        UnKnown,
        Up,
        Down,
        Left,
        Right,
        None,
    }

    internal enum BoardTileType
    {
        Obstruction,
        Damaged,
        ConnectedHorizontal,
        ConnectedVertical,
        ConnectedDownRight,
        ConnectedDownLeft,
        ConnectedUpRight,
        ConnectedUpLeft,

    }
    internal class BoardTile
    {
        public BoardTileType Type { get; private set; }
        public BoardTileDirection[] Directions { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }

        public int BaseCost { get; private set; }
        public BoardTile(int x, int y, BoardTileType type, BoardTileDirection[] directions, int baseCost)
        {
            X = x;
            Y = y;
            Type = type;
            Directions = directions;
            BaseCost = baseCost;
        }

        public bool CanConnectTo(BoardTile other, out BoardTileDirection direction)
        {
            direction = BoardTileDirection.None;

            var diff = (this.X - other.X, this.Y - other.Y);

            switch (diff)
            {
                case (0, -1):
                    if (other.Directions.Contains(BoardTileDirection.Up) || other.Directions.Contains(BoardTileDirection.UnKnown))
                    {
                        direction = BoardTileDirection.Down;
                        return true;
                    }
                    break;
                case (0, 1):
                    if (other.Directions.Contains(BoardTileDirection.Down) || other.Directions.Contains(BoardTileDirection.UnKnown))
                    {
                        direction = BoardTileDirection.Up;
                        return true;
                    }
                    break;
                case (-1, 0):
                    if (other.Directions.Contains(BoardTileDirection.Left) || other.Directions.Contains(BoardTileDirection.UnKnown))
                    {
                        direction = BoardTileDirection.Right;
                        return true;
                    }
                    break;
                case (1, 0):
                    if (other.Directions.Contains(BoardTileDirection.Right) || other.Directions.Contains(BoardTileDirection.UnKnown))
                    {
                        direction = BoardTileDirection.Left;
                        return true;
                    }
                    break;
            }

            return false;


        }
    }
}
