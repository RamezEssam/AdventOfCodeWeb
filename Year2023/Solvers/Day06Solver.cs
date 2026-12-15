using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day06Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 6;

        public string SolvePart1(string input)
        {
            var doc = new RaceDocument(input);
            return doc.GetWinningDistances().ToString();
        }

        public string SolvePart2(string input)
        {
            var doc = new RaceDocument(input);
            return doc.GetWinningDistance().ToString();
        }
    }
}
