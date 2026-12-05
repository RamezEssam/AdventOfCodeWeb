using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCodeCore.Utilities
{

    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Combinatorics<T>
    {
        private readonly IReadOnlyList<T> _items;

        public Combinatorics(IEnumerable<T> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            _items = items.ToList();
        }

        // ---------------- Combinations (order doesn't matter) ----------------

        public IEnumerable<IReadOnlyList<T>> GetCombinations(int n)
        {
            ValidateN(n);

            var indices = new int[n];
            for (int i = 0; i < n; i++) indices[i] = i;

            while (true)
            {
                yield return Pick(indices);

                int pos = n - 1;
                while (pos >= 0 && indices[pos] == _items.Count - n + pos)
                    pos--;

                if (pos < 0) yield break;

                indices[pos]++;
                for (int i = pos + 1; i < n; i++)
                    indices[i] = indices[i - 1] + 1;
            }
        }

        public long CountCombinations(int n)
        {
            if (n < 0 || n > _items.Count) return 0;
            n = Math.Min(n, _items.Count - n);
            long result = 1;
            for (int i = 1; i <= n; i++)
                result = result * (_items.Count - n + i) / i;
            return result;
        }

        // ---------------- Permutations (order matters) ----------------

        /// <summary>
        /// All ordered arrangements of n elements. Omit n to permute the whole list.
        /// </summary>
        public IEnumerable<IReadOnlyList<T>> GetPermutations(int? n = null)
        {
            int size = n ?? _items.Count;
            ValidateN(size);

            var indices = new int[size];
            var used = new bool[_items.Count];
            return Permute(indices, used, 0);
        }

        private IEnumerable<IReadOnlyList<T>> Permute(int[] indices, bool[] used, int depth)
        {
            if (depth == indices.Length)
            {
                yield return Pick(indices);
                yield break;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                if (used[i]) continue;

                used[i] = true;
                indices[depth] = i;

                foreach (var p in Permute(indices, used, depth + 1))
                    yield return p;

                used[i] = false;
            }
        }

        public long CountPermutations(int? n = null)
        {
            int size = n ?? _items.Count;
            if (size < 0 || size > _items.Count) return 0;
            long result = 1;
            for (int i = 0; i < size; i++)
                result *= _items.Count - i;   // m * (m-1) * ... * (m-n+1)
            return result;
        }

        // ---------------- Permutations with replacement (order matters, repeats allowed) ----------------

        /// <summary>
        /// All ordered sequences of length n where each position can be any element,
        /// including ones already used (the Cartesian product of the list with itself n times).
        /// Unlike <see cref="GetPermutations"/>, n may exceed the number of items.
        /// </summary>
        public IEnumerable<IReadOnlyList<T>> GetPermutationsWithReplacement(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "n must be non-negative.");

            return PermuteWithReplacement(new int[n], 0);
        }

        private IEnumerable<IReadOnlyList<T>> PermuteWithReplacement(int[] indices, int depth)
        {
            if (depth == indices.Length)
            {
                yield return Pick(indices);
                yield break;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                indices[depth] = i;

                foreach (var p in PermuteWithReplacement(indices, depth + 1))
                    yield return p;
            }
        }

        public long CountPermutationsWithReplacement(int n)
        {
            if (n < 0) return 0;
            long result = 1;
            for (int i = 0; i < n; i++)
                result *= _items.Count;   // m^n
            return result;
        }

        // ---------------- Helpers ----------------

        private T[] Pick(int[] indices)
        {
            var result = new T[indices.Length];
            for (int i = 0; i < indices.Length; i++) result[i] = _items[indices[i]];
            return result;
        }

        private void ValidateN(int n)
        {
            if (n < 0 || n > _items.Count)
                throw new ArgumentOutOfRangeException(nameof(n), $"n must be between 0 and {_items.Count}.");
        }
    }
}

