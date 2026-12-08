using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day08Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 8;



        public string SolvePart1(string input)
        {
            var wordPass = new WordPass(input);
            return wordPass.GeneratePassword();

        }

        public string SolvePart2(string input)
        {
            var wordPass = new WordPass(input);
            return wordPass.GeneratePassword(100000000000000); 
        }



 
    }
}
