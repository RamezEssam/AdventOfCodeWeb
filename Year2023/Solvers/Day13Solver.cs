using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day13Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 13;

        public string SolvePart1(string input)
        {
            var terrainMap = new TerrainMap(input);
            return terrainMap.Summary().ToString();

        }

        public string SolvePart2(string input)
        {
            var terrainMap = new TerrainMap(input);
            return terrainMap.Summary(broken: true).ToString();
        }
    }
}
