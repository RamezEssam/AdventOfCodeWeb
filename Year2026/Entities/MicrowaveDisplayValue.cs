using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal class MicrowaveDisplayValue
    {
        private int NumericalDisplayValue { get; set; } = 0;

        private string TextDisplayValue = "0";

        public void SetDisplayValue(string value)
        {
            if (int.TryParse(value, out int result)) 
            {
                NumericalDisplayValue = result;
                this.TextDisplayValue = value;
            }else
            {
                throw new ArgumentException($"Invalid Display Value: {value}");
            }
        }

        public int GetDisplayValue() => NumericalDisplayValue;

        public string GetTextDisplayValue() => TextDisplayValue;
    }
}
