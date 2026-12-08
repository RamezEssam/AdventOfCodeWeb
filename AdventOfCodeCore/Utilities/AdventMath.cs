using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCodeCore.Utilities
{
    public class AdventMath
    {
        public static ulong ISqrt(ulong x)
        {
            ulong r = (ulong)Math.Sqrt(x);            // close, but may be off by one
            if (r > uint.MaxValue) r = uint.MaxValue; // keeps r*r from overflowing
            while (r * r > x) r--;
            while (r < uint.MaxValue && (r + 1) * (r + 1) <= x) r++;
            return r;
        }
    }
}
