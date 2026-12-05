using AdventOfCodeCore;
using System.Text;
using System.Text.RegularExpressions;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day05Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 5;



        public string SolvePart1(string input)
        {
            var microwave = ParseInput(input);
            return microwave.GetReachableScreenValues(3, useCheckedPush: false).ToString();
            
        }

        public string SolvePart2(string input)
        {
            var microwave = ParseInput(input);
            // "Any number of presses": with the 4-digit cap there are only finitely many
            // screens, so the search stops by itself once no new screen appears.
            return microwave.GetReachableScreenValues(int.MaxValue).ToString();
        }

        private FancyMicrowave ParseInput(string input) 
        {
            string[] parts = input.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            var appendRegex = new Regex(@"\[(\d)\]", RegexOptions.Compiled);
            var mulRegex = new Regex(@"\[\*(\d)\]", RegexOptions.Compiled);
            var divRegex = new Regex(@"\[/(\d)\]", RegexOptions.Compiled);
            var repRegex = new Regex(@"\[(\d)->(\d)\]", RegexOptions.Compiled);
            var octRegex = new Regex(@"\[oct\]", RegexOptions.Compiled);
            var bkspRegex = new Regex(@"\[bksp\]", RegexOptions.Compiled);

            List<MicrowaveButton> buttons = new();

            foreach (var item in parts)
            {
                var appendMatch = appendRegex.Match(item);
                var mulMatch = mulRegex.Match(item);
                var divMatch = divRegex.Match(item);
                var repMatch = repRegex.Match(item);
                var octMatch = octRegex.Match(item);
                var bkspMatch = bkspRegex.Match(item);

                if (appendMatch.Success)
                {
                    buttons.Add(new AppendButton("Append", appendMatch.Groups[1].Value));

                }
                else if (mulMatch.Success)
                {
                    buttons.Add(new MultiplyButton("Multiply", int.Parse(mulMatch.Groups[1].Value)));
                }
                else if (divMatch.Success)
                {
                    buttons.Add(new DivideButton("Divide", int.Parse(divMatch.Groups[1].Value)));
                }
                else if (repMatch.Success)
                {
                    buttons.Add(new ReplaceButton("Replace", repMatch.Groups[1].Value, repMatch.Groups[2].Value));
                }
                else if (octMatch.Success)
                {
                    buttons.Add(new OctalButton("Octal"));
                }
                else if (bkspMatch.Success) 
                {
                    buttons.Add(new BackSpaceButton("BackSpace"));
                }
                
            }

            return new FancyMicrowave(buttons);
        }

 
    }
}
