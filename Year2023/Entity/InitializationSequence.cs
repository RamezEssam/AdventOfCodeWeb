using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal record struct Lens(string Label, int FocalLength);

    internal class InitializationSequence
    {
        private static readonly Regex StepRegex = new Regex(@"^(\w+)([-=])(\d+)?$", RegexOptions.Compiled);


        private List<string> Steps = new();

        private Dictionary<long, List<Lens>> HASHMAP = new Dictionary<long, List<Lens>>();

        public InitializationSequence(string input)
        {
            var stripped = input.Replace("\r", "").Replace("\n", "");
            Steps = stripped.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            foreach (var item in Steps)
            {
                var stepMatch = StepRegex.Match(item);
                if (stepMatch.Success)
                {
                    var label = stepMatch.Groups[1].Value;
                    var sign = stepMatch.Groups[2].Value;
                    var focalLength = stepMatch.Groups[3].Value;

                    var key = HashStep(label);
                    switch (sign)
                    {
                        case "=":
                            var lens = new Lens(label, int.Parse(focalLength));
                            if (HASHMAP.TryGetValue(key, out var lenses))
                            {
                                var index = lenses.FindIndex(l => l.Label == label);
                                if (index != -1)
                                    lenses[index] = lens;
                                else
                                    lenses.Add(lens);
                            }
                            else
                            {
                                HASHMAP.Add(key, [lens]);
                            }
                            break;

                        case "-":
                            if (HASHMAP.TryGetValue(key, out var existing))
                                existing.RemoveAll(l => l.Label == label);
                            break;

                        default:
                            throw new ArgumentException("unreachable");
                    }
                }

            }
        }

        private long HashStep(string step)
        {
            long hash = 0;
            foreach (var c in step)
            {
                hash += (int)c;
                hash *= 17;
                hash %= 256;
            }
            return hash;
        }

        public long HashSteps()
        {
            long total = 0;
            foreach (var step in Steps)
            {
                total += HashStep(step);
            }

            return total;
        }

        public long FocusingPower()
        {
            long total = 0;
            foreach (var item in HASHMAP)
            {
                for(int i = 0; i < item.Value.Count; ++i)
                {
                    total += (item.Key + 1) * (i + 1) * (item.Value[i].FocalLength);
                }
            }
            return total;
        }
    }
}
