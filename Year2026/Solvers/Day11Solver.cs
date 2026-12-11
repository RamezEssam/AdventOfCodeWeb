using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day11Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 11;



        public string SolvePart1(string input)
        {
            var compiler = new WarehouseCompiler(input, 2026);
            return compiler.CompileAndRun().ToString();

        }

        public string SolvePart2(string input)
        {
            var compiler = new WarehouseCompiler(input, 0, 2026);
            return compiler.CountInitialValuesReachingTarget().ToString();
        }



 
    }
}
