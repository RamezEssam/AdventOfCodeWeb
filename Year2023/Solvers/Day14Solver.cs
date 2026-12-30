using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day14Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 14;

        public string SolvePart1(string input)
        {
            var platformMap = new PlatformMap(input);
            return platformMap.CountLoad().ToString();

        }

        public string SolvePart2(string input)
        {
            var platformMap = new PlatformMap(input);
            return platformMap.CountLoadCycled().ToString();
        }
    }
}
