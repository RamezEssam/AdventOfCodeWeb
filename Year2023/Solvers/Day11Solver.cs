using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day11Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 11;

        public string SolvePart1(string input)
        {
            var galaxyMap = new GalaxyMap(input);
            return galaxyMap.SumShortestPaths(2).ToString();

        }

        public string SolvePart2(string input)
        {
            var galaxyMap = new GalaxyMap(input);
            return galaxyMap.SumShortestPaths(1000000).ToString();
        }
    }
}
