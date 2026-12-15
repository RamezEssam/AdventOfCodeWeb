using AdventOfCodeCore;
using Year2023.Entity;

namespace Year2023.Solvers
{
    public class Day05Solver : ISolver
    {
        public int Year => 2023;

        public int Day => 5;

        public string SolvePart1(string input)
        {
            var almanac = new FertilizerAlmanac(input);
            return almanac.FindLowestLocation().ToString();
        }

        public string SolvePart2(string input)
        {
            var almanac = new FertilizerAlmanac(input);
            return almanac.FindLowestLocationRanges().ToString();
        }
    }
}
