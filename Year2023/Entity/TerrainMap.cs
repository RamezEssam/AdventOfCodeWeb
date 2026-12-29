using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Year2023.Entity
{
    internal class TerrainMap
    {
        private List<(uint[] Rows, uint[]Columns)> Maps = new();

        static uint ToBits(string s) =>
            s.Aggregate(0u, (acc, ch) => (acc << 1) | (ch == '#' ? 1u : 0u));

        public TerrainMap(string input) 
        {
            var maps = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var map in maps) 
            {
                string[] rows = map.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string[] cols = Enumerable.Range(0, rows[0].Length)
                                    .Select(c => string.Concat(rows.Select(r => r[c])))
                                    .ToArray();
                uint[] rowBits = rows.Select(ToBits).ToArray();
                uint[] colBits = cols.Select(ToBits).ToArray();
                Maps.Add((rowBits, colBits));

            }
        }

        private static int FindReflection(uint[] lines)
        {
            for (int i = 1; i < lines.Length; i++)
            {
                int a = i - 1, b = i;
                while (a >= 0 && b < lines.Length && lines[a] == lines[b])
                {
                    a--;
                    b++;
                }
                if (a < 0 || b == lines.Length) return i;   // reached an edge: mirror
            }
            return 0;
        }

        private static int FindReflectionBroken(uint[] lines)
        {
            for (int i = 1; i < lines.Length; i++)
            {
                uint diff = 0;
                for (int a = i - 1, b = i; a >= 0 && b < lines.Length && diff <= 1; a--, b++)
                    diff += uint.PopCount(lines[a] ^ lines[b]);

                if (diff == 1) return i;
            }
            return 0;
        }




        public long Summary(bool broken=false)
        {
            if (broken) return Maps.Select(m => 100L * FindReflectionBroken(m.Rows) + FindReflectionBroken(m.Columns)).Sum();
            return Maps.Select(m => 100L * FindReflection(m.Rows) + FindReflection(m.Columns)).Sum();
        }


    }
}
