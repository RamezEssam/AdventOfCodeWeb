using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day12Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 12;

        public string SolvePart1(string input)
        {
            var conditionREcords = new ConditionRecords(input);
            return conditionREcords.TotalArrangments().ToString();

        }

        public string SolvePart2(string input)
        {
            var conditionREcords = new ConditionRecords(input);
            return conditionREcords.TotalUnfoldedArrangements().ToString();
        }
    }
}
