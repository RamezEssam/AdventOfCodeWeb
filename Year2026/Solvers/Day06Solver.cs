using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day06Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 6;



        public string SolvePart1(string input)
        {
            
            var obscuredAirfield = new ObscuredAirfield(input);
            return obscuredAirfield.GetMiddleLight().ToString();

        }

        public string SolvePart2(string input)
        {
            var obscuredAirfield = new ObscuredAirfield(input);
            var result = obscuredAirfield.GetCoordinate(2026);
            return $"{result.X},{result.Y}";
        }



 
    }
}
