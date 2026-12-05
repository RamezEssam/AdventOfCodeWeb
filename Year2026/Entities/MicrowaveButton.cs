using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal abstract class MicrowaveButton
    {
        public string Name = string.Empty;

        public const int MaxDisplayDigits = 4;

        public abstract string Push(MicrowaveDisplayValue screenValue);

        /// <summary>
        /// Like <see cref="Push"/>, but does nothing (returns the current screen unchanged)
        /// if the result would show more than <see cref="MaxDisplayDigits"/> digits.
        /// </summary>
        public string PushChecked(MicrowaveDisplayValue screenValue)
        {
            var result = Push(screenValue);
            return result.Length > MaxDisplayDigits ? screenValue.GetTextDisplayValue() : result;
        }
    }

    internal class AppendButton : MicrowaveButton
    {
        private readonly string AppendValue = string.Empty;

        public AppendButton(string name, string appendValue) 
        {
            this.Name = name;
            this.AppendValue = appendValue;
        }

        public override string Push(MicrowaveDisplayValue screenValue)
        {
            if (screenValue.GetTextDisplayValue() == string.Empty) 
            {
                return this.AppendValue;

            }else if (screenValue.GetTextDisplayValue() == "0")
            {
                return this.AppendValue;
            }else
            {
                return $"{screenValue.GetTextDisplayValue()}{this.AppendValue}";
            }
        }
    }

    internal class MultiplyButton : MicrowaveButton
    {
        private readonly int MultiplyValue = 0;

        public MultiplyButton(string name, int multiplyValue)
        {
            this.Name = name;
            this.MultiplyValue = multiplyValue;
        }

        public override string Push(MicrowaveDisplayValue screenValue)
        {
            return (screenValue.GetDisplayValue() * this.MultiplyValue).ToString();
        }
    }

    internal class DivideButton : MicrowaveButton
    {

        private readonly int DivideValue = 1;

        public DivideButton(string name, int divideValue)
        {
            this.Name = name;
            this.DivideValue = divideValue == 0 ? throw new ArgumentException("Can not divide by zero") : divideValue;
        }

        public override string Push(MicrowaveDisplayValue screenValue)
        {
            return (screenValue.GetDisplayValue() / this.DivideValue).ToString();
        }
    }

    internal class ReplaceButton : MicrowaveButton
    {

        private readonly string SourceValue = string.Empty;
        private readonly string TargetValue = string.Empty;

        public ReplaceButton(string name, string sourceValue, string targetValue)
        {
            this.Name = name;
            this.SourceValue = int.TryParse(sourceValue, out int _) ? sourceValue : throw new ArgumentException("can not accept non numerical values");
            this.TargetValue = int.TryParse(targetValue, out int _) ? targetValue : throw new ArgumentException("can not accept non numerical values");
        }
        public override string Push(MicrowaveDisplayValue screenValue)
        {
            return screenValue.GetTextDisplayValue().Replace(this.SourceValue, this.TargetValue);
        }
    }

    internal class OctalButton : MicrowaveButton
    {
        public OctalButton(string name)
        {
            this.Name= name;
        }

        public override string Push(MicrowaveDisplayValue screenValue)
        {
            return Convert.ToString(screenValue.GetDisplayValue(), 8);
        }
    }

    internal class BackSpaceButton : MicrowaveButton
    {
        public BackSpaceButton(string name)
        {
            this.Name = name;
        }

        public override string Push(MicrowaveDisplayValue screenValue)
        {
            if (screenValue.GetTextDisplayValue().Length <= 1)
            {
                return "0";
            }else
            {
                var screen = screenValue.GetTextDisplayValue();
                return screen.Remove(screen.Length - 1);
            }
        }
    }
}
