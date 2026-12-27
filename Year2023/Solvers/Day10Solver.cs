using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day10Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 10;

        public string SolvePart1(string input)
        {
            var maze = new PipeMaze(input);
            return maze.FurthestPoint().ToString();

        }

        public string SolvePart2(string input)
        {
            var maze = new PipeMaze(input);
            return maze.CountEnclosedTiles().ToString();
        }
    }
}
