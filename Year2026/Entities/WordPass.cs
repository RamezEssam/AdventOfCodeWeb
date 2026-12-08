using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using AdventOfCodeCore.Utilities;

namespace Year2026.Entities
{
    internal class WordPass
    {
        private readonly string Seed;

        private readonly int PasswordStart;

        private readonly int PasswordLength;

        public WordPass(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (lines.Length < 3)
            {
                throw new ArgumentException("Input must contain at least 3 lines: seed, password start, and password length.");

            }

            var seedPart = lines[0].Split(": ");
            if (seedPart.Length < 2)
            {
                throw new ArgumentException("Invalid seed line format.");
            }
            Seed = seedPart[1];

            var passwordStartPart = lines[1].Split(": ");
            if (passwordStartPart.Length < 2)
            {
                throw new ArgumentException("Invalid password start line format.");
            }
            PasswordStart = int.Parse(passwordStartPart[1]);

            var passwordLengthPart = lines[2].Split(": ");
            if (passwordLengthPart.Length < 2)
            {
                throw new ArgumentException("Invalid password length line format.");
            }
            PasswordLength = int.Parse(passwordLengthPart[1]);
        }




        public string GeneratePassword()
        {
            var password = new StringBuilder(Seed);

            var index = 0;

            while (true)
            {
                if (password.Length >= PasswordStart + PasswordLength) break;

                var currentSlice = password.ToString(index, index == 0 ? 1 : index + 1);

                password.Append(new string(currentSlice.Reverse().ToArray()));
                
                index++;
            }
            return password.ToString(PasswordStart - 1, PasswordLength);
        }

        private static char NthChar(string seed, ulong n)
        {
            int m = seed.Length;
            while (n >= (ulong)m)
            {
                ulong t = n - (ulong)m;
                ulong r = (AdventMath.ISqrt(8 * t + 1) - 1) / 2;  // r = k - 1
                ulong k = r + 1;
                ulong j = n - ((ulong)m + r * (r + 1) / 2);
                n = 2 * k - 2 - j; // This line encodes the puzzle rule. Chunk k is the window of k characters starting at index k−1, reversed
            }
            return seed[(int)n];
        }

        public string GeneratePassword(ulong start)
        {
            var sb = new StringBuilder();

            for (ulong i = start + (ulong)(PasswordStart) - 1; i < start + (ulong)(PasswordStart) - 1 + (ulong)PasswordLength; i++)
            {
                sb.Append(NthChar(Seed, i));
            }
            return sb.ToString();
        }
    }
}
