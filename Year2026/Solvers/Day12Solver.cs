using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2026.Entities;

namespace Year2026.Solvers
{
    class Day12Solver : ISolver
    {
        public int Year => 2026;

        public int Day => 12;

        public string SolvePart1(string input)
        {
            var unfathomableWorkshop = new UnfathomableWorkshop(input);
            return unfathomableWorkshop.ShortestCrossing('T', 8).ToString();
        }

        public string SolvePart2(string input)
        {
            return SolverResult.NotImplemented;
        }
    }
}
