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

        // Part 2: fill every damaged tile so all traces form one single closed loop, then cost the whole board
        public long CalculateFullPrintingCost()
        {
            this.Fix(); // lock in forced tiles first to shrink the search
            if (!CompleteLoop())
            {
                throw new InvalidOperationException("No filling makes the board a single connected loop.");
            }
            return CalcualtePrintingCost();
        }

        private static readonly (BoardTileType Type, BoardTileDirection[] Directions, int BaseCost)[] TraceShapes =
        [
            (BoardTileType.ConnectedVertical, [BoardTileDirection.Up, BoardTileDirection.Down], 2),
            (BoardTileType.ConnectedHorizontal, [BoardTileDirection.Left, BoardTileDirection.Right], 3),
            (BoardTileType.ConnectedDownRight, [BoardTileDirection.Down, BoardTileDirection.Right], 5),
            (BoardTileType.ConnectedDownLeft, [BoardTileDirection.Down, BoardTileDirection.Left], 7),
            (BoardTileType.ConnectedUpRight, [BoardTileDirection.Up, BoardTileDirection.Right], 11),
            (BoardTileType.ConnectedUpLeft, [BoardTileDirection.Up, BoardTileDirection.Left], 13),
        ];

        // Backtracking over non-obstruction tiles in reading order (iterative, so big boards don't overflow the stack).
        // A tile's up/left sides are dictated by tiles already placed; only down/right are real choices.
        // A union-find with rollback rejects any loop that closes before the very last tile.
        private bool CompleteLoop()
        {
            var cells = new List<(int Y, int X)>();
            var free = new bool[Height, Width];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Tiles[y, x].Type == BoardTileType.Obstruction) continue;
                    cells.Add((y, x));
                    free[y, x] = Tiles[y, x].Type == BoardTileType.Damaged;
                }
            }

            int n = cells.Count;
            // A single loop on a grid alternates checkerboard colours, so it needs an even tile count
            if (n == 0 || n % 2 != 0) return false;

            var parent = new int[Height * Width];
            var size = new int[Height * Width];
            for (int k = 0; k < parent.Length; k++) { parent[k] = k; size[k] = 1; }
            var history = new Stack<int>(); // roots attached by each union, for rollback
            var unionsAt = new int[n];
            var choice = new int[n];
            Array.Fill(choice, -1);

            int Find(int a) { while (parent[a] != a) a = parent[a]; return a; }

            void Rollback(int i)
            {
                for (int k = 0; k < unionsAt[i]; k++)
                {
                    var child = history.Pop();
                    size[parent[child]] -= size[child];
                    parent[child] = child;
                }
                unionsAt[i] = 0;
            }

            // Connects tile a to b; false if they were already connected (a loop closes)
            bool Connect(int i, int a, int b)
            {
                int ra = Find(a), rb = Find(b);
                if (ra == rb) return false;
                if (size[ra] < size[rb]) (ra, rb) = (rb, ra);
                parent[rb] = ra;
                size[ra] += size[rb];
                history.Push(rb);
                unionsAt[i]++;
                return true;
            }

            int i = 0;
            while (i >= 0 && i < n)
            {
                var (y, x) = cells[i];
                Rollback(i); // undo the previous option tried here, if any

                bool placed = false;
                int optionCount = free[y, x] ? TraceShapes.Length : 1;
                while (!placed && ++choice[i] < optionCount)
                {
                    var shape = free[y, x]
                        ? TraceShapes[choice[i]]
                        : (Tiles[y, x].Type, Tiles[y, x].Directions, Tiles[y, x].BaseCost);

                    if (!Fits(y, x, shape.Directions, free)) continue;
                    if (free[y, x]) Tiles[y, x] = new BoardTile(x, y, shape.Type, shape.Directions, shape.BaseCost);

                    int id = y * Width + x;
                    bool ok = true;
                    if (shape.Directions.Contains(BoardTileDirection.Up) && !Connect(i, id, id - Width))
                        ok = i == n - 1; // only the last tile may close the loop
                    if (ok && shape.Directions.Contains(BoardTileDirection.Left) && !Connect(i, id, id - 1))
                        ok = i == n - 1;

                    if (!ok) { Rollback(i); continue; }
                    placed = true;
                }

                if (!placed)
                {
                    choice[i] = -1;
                    if (free[y, x]) Tiles[y, x] = new BoardTile(x, y, BoardTileType.Damaged, [BoardTileDirection.UnKnown], 0);
                    i--;
                    continue;
                }
                i++;
            }
            return i == n;
        }

        // Checks a shape against placed tiles above/left (must match exactly) and the unplaced tiles below/right
        private bool Fits(int y, int x, BoardTileDirection[] dirs, bool[,] free)
        {
            bool up = dirs.Contains(BoardTileDirection.Up);
            bool down = dirs.Contains(BoardTileDirection.Down);
            bool left = dirs.Contains(BoardTileDirection.Left);
            bool right = dirs.Contains(BoardTileDirection.Right);

            bool aboveConnects = y > 0 && Tiles[y - 1, x].Directions.Contains(BoardTileDirection.Down);
            if (up != aboveConnects) return false;
            bool leftConnects = x > 0 && Tiles[y, x - 1].Directions.Contains(BoardTileDirection.Right);
            if (left != leftConnects) return false;

            if (down && (y == Height - 1 || Tiles[y + 1, x].Type == BoardTileType.Obstruction)) return false;
            if (y < Height - 1 && !free[y + 1, x] && Tiles[y + 1, x].Type != BoardTileType.Obstruction
                && Tiles[y + 1, x].Directions.Contains(BoardTileDirection.Up) != down) return false;

            if (right && (x == Width - 1 || Tiles[y, x + 1].Type == BoardTileType.Obstruction)) return false;
            if (x < Width - 1 && !free[y, x + 1] && Tiles[y, x + 1].Type != BoardTileType.Obstruction
                && Tiles[y, x + 1].Directions.Contains(BoardTileDirection.Left) != right) return false;

            return true;
        }
    }
}
