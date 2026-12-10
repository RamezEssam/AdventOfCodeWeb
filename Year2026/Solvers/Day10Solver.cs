using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day10Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 10;



        public string SolvePart1(string input)
        {
            var regionMap = new RegionMap(input);
            return regionMap.GetAllShortestPaths().ToString();

        }

        public string SolvePart2(string input)
        {
            var regionMap = new RegionMap(input);
            return regionMap.GetAllShortestPathsSimul().ToString();
        }



 
    }
}
