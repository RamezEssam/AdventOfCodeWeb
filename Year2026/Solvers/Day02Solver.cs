using AdventOfCodeCore;

namespace Year2026.Solvers
{
    public class Day02Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 2;

        public string SolvePart1(string input)
        {
            char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
            var n = waypoints.Length;
            var map = new Dictionary<char, int>();
            for (int i = 0; i < waypoints.Length; i++)
            {
                map[waypoints[i]] = i;
            }
            int index = 0;
            long distance = 0;
            for (int i = 0; i < input.Length; i++)
            {
                var nxt = input[i];

                var target_index = map[nxt];
                // calculate the circular distance between index and target_index
                distance += ((target_index - index - 1) % n + n) % n + 1;
                index = target_index;
                
            }
            return distance.ToString();
        }

        public string SolvePart2(string input)
        {
            return SolverResult.NotImplemented;
        }
    }
}
