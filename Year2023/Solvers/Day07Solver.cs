using AdventOfCodeCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Year2023.Entity;

namespace Year2023.Solvers
{
    internal class Day07Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 7;

        public string SolvePart1(string input)
        {
            var camelCards = new CamelCards(input);
            return camelCards.GetTotalWinnings().ToString();
        }

        public string SolvePart2(string input)
        {
            var camelCards = new CamelCards(input, enableJoker: true);
            return camelCards.GetTotalWinnings().ToString();
        }
    }
}
