using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Year2023.Entity
{
    internal class OASIS
    {
        private List<List<long>> Sequences = new();

        public OASIS(string input)
        {
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach(var line in lines)
            {
                var sequence = line.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                   .Select(x => long.Parse(x))
                                   .ToList();

                Sequences.Add(sequence);
                
            }
        }


        private long NextValue(List<long> sequence)
        {
            if (sequence.All(x => x == 0)) return 0;

            List<long> nxtSeq = new();

            for(int i =1; i < sequence.Count; ++i)
            {
                nxtSeq.Add(sequence[i] - sequence[i - 1]);
            }

            return sequence[sequence.Count - 1] + NextValue(nxtSeq);
        }

        private long PreviousValue(List<long> sequence)
        {
            if (sequence.All(x => x == 0)) return 0;

            List<long> nxtSeq = new();

            for (int i = 1; i < sequence.Count; ++i)
            {
                nxtSeq.Add(sequence[i] - sequence[i - 1]);
            }

            return sequence[0] - PreviousValue(nxtSeq);
        }

        public long SumNextValues()
        {
            return Sequences.Select(x => NextValue(x)).Sum();
        }

        public long SumPreviousValues()
        {
            return Sequences.Select(x => PreviousValue(x)).Sum();
        }
    }
}
