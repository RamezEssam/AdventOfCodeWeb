using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day09Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 9;



        public string SolvePart1(string input)
        {
            var board = new MainBoard(input);
            return board.CalcualtePrintingCost().ToString();

        }

        public string SolvePart2(string input)
        {
            var board = new MainBoard(input);
            return board.CalculateFullPrintingCost().ToString();
        }



 
    }
}
