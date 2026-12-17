using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day08Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 8;

        public string SolvePart1(string input)
        {
            var map = new WastelandMap(input);
            return map.GetNumberOfSteps("AAA", "ZZZ").ToString();
        }

        public string SolvePart2(string input)
        {
            var map = new WastelandMap(input);
            return map.GetNumberOfStepsParallel("A", "Z").ToString();
        }
    }
}
