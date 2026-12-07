using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day07Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 7;



        public string SolvePart1(string input)
        {
            var lavaFlows = new LavaFlows(input);
            return lavaFlows.GetLocation("SHOVEL").GetCoordinate().ToString();

        }

        public string SolvePart2(string input)
        {
            var solution = new LavaFlowEquations(input).Solve("X");
            return solution.Coordinate is { } coordinate ? coordinate.ToString() : solution.ToString();
        }



 
    }
}
