using AdventOfCodeCore;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day03Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 3;



        public string SolvePart1(string input)
        {

            var forestMap = new ForestMap(input);
            return forestMap.CountGridAlignedSquares().ToString();
        }

        public string SolvePart2(string input)
        {

            var forestMap = new ForestMap(input);
            return forestMap.CountNonGridAlignedSquares().ToString();
        }
    }
}
