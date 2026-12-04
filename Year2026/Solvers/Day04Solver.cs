using AdventOfCodeCore;
using System.Text;
using Year2026.Entities;

namespace Year2026.Solvers
{
    public class Day04Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 4;



        public string SolvePart1(string input)
        {
            var barcodes = ParseInput(input);
            return barcodes.Select(x => x.Encode()).Sum().ToString();
            
        }

        public string SolvePart2(string input)
        {
            var barcode = ParseBarcode(input);
            return barcode.Encode().ToString();
        }

        private List<Barcode> ParseInput(string input)
        {
            var barcodes = new List<Barcode>();
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
            {
                barcodes.Add(new Barcode(line));
            }
            return barcodes;
        }

        private Barcode ParseBarcode(string input)
        {
            var sb = new StringBuilder();
            foreach (var c in input)
            {
                if (c != '\r' && c != '\n')
                {
                    sb.Append(c);
                }
            }
            return new Barcode(sb.ToString());
        }
    }
}
