using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day15Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 15;

        public string SolvePart1(string input)
        {
            var initSequence = new InitializationSequence(input);
            return initSequence.HashSteps().ToString();

        }

        public string SolvePart2(string input)
        {
            var initSequence = new InitializationSequence(input);
            return initSequence.FocusingPower().ToString();
        }
    }
}
