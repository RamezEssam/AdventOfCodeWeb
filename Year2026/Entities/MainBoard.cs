using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal class MainBoard
    {
        public int Height { get; private set; }

        public int Width { get; private set; }

        public BoardTile[,] Tiles { get; private set; }

        private MainBoard(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new BoardTile[height, width];
        }


        public MainBoard(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Width = lines[0].Length;
            Height = lines.Length;
            Tiles = new BoardTile[Height, Width];

            for(int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    var tileChar = lines[y][x];
                    BoardTileType type;
                    BoardTileDirection[] directions;
                    int baseCost;
                    switch (tileChar)
                    {
                        case '#':
                            type = BoardTileType.Obstruction;
                            directions = new BoardTileDirection[] { BoardTileDirection.None };
                            baseCost = 0;
                            break;
                        case '.':
                            type = BoardTileType.Damaged;
                            directions = new BoardTileDirection[] { BoardTileDirection.UnKnown };
                            baseCost = 0;
                            break;
                        case '|':
                            type = BoardTileType.ConnectedVertical;
                            directions = new BoardTileDirection[] { BoardTileDirection.Up, BoardTileDirection.Down };
                            baseCost = 2;
                            break;
                        case '-':
                            type = BoardTileType.ConnectedHorizontal;
                            directions = new BoardTileDirection[] { BoardTileDirection.Left, BoardTileDirection.Right };
                            baseCost = 3;
                            break;
                        case 'F':
                            type = BoardTileType.ConnectedDownRight;
                            directions = new BoardTileDirection[] { BoardTileDirection.Down, BoardTileDirection.Right };
                            baseCost = 5;
                            break;
                        case '7':
                            type = BoardTileType.ConnectedDownLeft;
                            directions = new BoardTileDirection[] { BoardTileDirection.Down, BoardTileDirection.Left };
                            baseCost = 7;
                            break;
                        case 'L':
                            type = BoardTileType.ConnectedUpRight;
                            directions = new BoardTileDirection[] { BoardTileDirection.Up, BoardTileDirection.Right };
                            baseCost = 11;
                            break;
                        case 'J':
                            type = BoardTileType.ConnectedUpLeft;
                            directions = new BoardTileDirection[] { BoardTileDirection.Up, BoardTileDirection.Left };
                            baseCost = 13;
                            break;
                        default:
                            throw new ArgumentException($"Invalid tile character '{tileChar}' at position ({x}, {y}).");
                    }
                    Tiles[y, x] = new BoardTile(x, y, type, directions, baseCost);
                }
            }
        }


        private BoardTile[] GetNeighbors(BoardTile tile)
        {
            var neighbors = new List<BoardTile>();
            if (tile.Y > 0) neighbors.Add(Tiles[tile.Y - 1, tile.X]); // Up
            if (tile.Y < Height - 1) neighbors.Add(Tiles[tile.Y + 1, tile.X]); // Down
            if (tile.X > 0) neighbors.Add(Tiles[tile.Y, tile.X - 1]); // Left
            if (tile.X < Width - 1) neighbors.Add(Tiles[tile.Y, tile.X + 1]); // Right  
            return neighbors.ToArray();
        }

        private void Fix()
        {
            var fixedtiles = false;
            while (!fixedtiles)
            {
                var numFixed = 0;
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        var tile = Tiles[y, x];
                        switch (tile.Type) 
                        {
                            case BoardTileType.Damaged:
                                var neighbors = GetNeighbors(tile);
                                var candidateDirections = new List<BoardTileDirection>();
                                var forcedDirections = new List<BoardTileDirection>();
                                foreach (var nbr in neighbors)
                                {
                                    if (tile.CanConnectTo(nbr, out var direction))
                                    {
                                        candidateDirections.Add(direction);
                                        // A known trace pointing into this tile means the connection is required
                                        if (nbr.Type != BoardTileType.Damaged)
                                        {
                                            forcedDirections.Add(direction);
                                        }
                                    }
                                }
                                // Two known traces already point in: the shape is decided, regardless of damaged neighbors
                                if (forcedDirections.Count == 2)
                                {
                                    candidateDirections = forcedDirections;
                                }
                                if (candidateDirections.Count == 2)
                                {
                                    
                                    BoardTileType newTileType;
                                    int baseCost = 0;
                                    if (candidateDirections.Contains(BoardTileDirection.Up) && candidateDirections.Contains(BoardTileDirection.Down))
                                    {
                                        newTileType = BoardTileType.ConnectedVertical;
                                        baseCost = 2;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else if (candidateDirections.Contains(BoardTileDirection.Left) && candidateDirections.Contains(BoardTileDirection.Right))
                                    {
                                        newTileType = BoardTileType.ConnectedHorizontal;
                                        baseCost = 3;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else if (candidateDirections.Contains(BoardTileDirection.Down) && candidateDirections.Contains(BoardTileDirection.Right))
                                    {
                                        newTileType = BoardTileType.ConnectedDownRight;
                                        baseCost = 5;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else if (candidateDirections.Contains(BoardTileDirection.Down) && candidateDirections.Contains(BoardTileDirection.Left))
                                    {
                                        newTileType = BoardTileType.ConnectedDownLeft;
                                        baseCost = 7;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else if (candidateDirections.Contains(BoardTileDirection.Up) && candidateDirections.Contains(BoardTileDirection.Right))
                                    {
                                        newTileType = BoardTileType.ConnectedUpRight;
                                        baseCost = 11;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else if (candidateDirections.Contains(BoardTileDirection.Up) && candidateDirections.Contains(BoardTileDirection.Left))
                                    {
                                        newTileType = BoardTileType.ConnectedUpLeft;
                                        baseCost = 13;
                                        Tiles[y, x] = new BoardTile(x, y, newTileType, candidateDirections.ToArray(), baseCost);
                                        numFixed++;
                                    }
                                    else
                                    {
                                        continue; // Not a valid connection
                                    }
                                    
                                }
                                break;
                            default:
                                continue;

                        }
                    }
                }
                if (numFixed == 0) fixedtiles = true;
                
            }
 
        }


        public long CalcualtePrintingCost()
        {
            this.Fix();

            long cost = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    var tile = Tiles[y, x];
                    
                    if (tile.Type != BoardTileType.Obstruction && tile.Type != BoardTileType.Damaged)
                    {
                        var positionFactor = 1 + ((tile.X * 1000) + (tile.Y * 1));
                        cost += tile.BaseCost * positionFactor;
                    }
                }
            }
            return cost;
        }
    }
}
