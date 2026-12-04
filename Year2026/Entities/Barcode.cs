using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal class Barcode
    {
        private readonly string _barcode;

        public Barcode(string barcode)
        {
            _barcode = barcode;

        }

        public int Encode()
        {
            var n = _barcode.Length;
            for (int p = 1; p <= n; p++)
            {
                var slots = new char?[p];
                var ok = true;
                for (int i = 0; i < n && ok; i++)
                {
                    var c = _barcode[i];
                    if (c == '?') continue;
                    var j = i % p;
                    if (slots[j] == null) slots[j] = c;     // first fixed letter in this slot
                    else if (slots[j] != c) ok = false;     // conflict, so p doesn't work
                }
                if (ok) return p;
            }
            return n; // only reached when the barcode is empty
        }
    }
}
