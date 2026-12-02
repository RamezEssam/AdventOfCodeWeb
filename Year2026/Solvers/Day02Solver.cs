using AdventOfCodeCore;
using System.Text;

namespace Year2026.Solvers
{
    public class Day02Solver : ISolver
    {
        public int Year => 2026;
        public int Day => 2;

        private int CircularDistance(int index, int target_index, int n)
        {
            return ((target_index - index - 1) % n + n) % n + 1;
        }

        private long FollowPath(string inputInstructions, char start, char[] waypoints)
        {
            var n = waypoints.Length;
            var map = new Dictionary<char, int>();
            for (int i = 0; i < waypoints.Length; i++)
            {
                map[waypoints[i]] = i;
            }
            int index = map[start];

            long distance = 0;
            for (int i = 0; i < inputInstructions.Length; i++)
            {
                var nxt = inputInstructions[i];
                var target_index = map[nxt];
                // calculate the circular distance between index and target_index
                distance += CircularDistance(index, target_index, n);
                index = target_index;

            }
            return distance;
        }

        private string GetLongestPath(string path, char[] waypoints)
        {
            int n = waypoints.Length;
            var map = new Dictionary<char, int>();
            for (int i = 0; i < path.Length; i++)
            {
                var key = path[i];
                if (map.ContainsKey(key))
                {
                    map[key] = map[key] + 1;
                }else
                {
                    map[key] = 1;
                }
                
            }
            StringBuilder sb = new();
            int start = 0;
            for (int step = 0; step < n; step++)
            {
                int index = ((start - step) % n + n) % n;
                char key = waypoints[index];
                while (map.TryGetValue(key, out int count) && count > 0)
                {
                    sb.Append(key);
                    map[key] = count - 1;
                }
            }
            return sb.ToString();
        }

        public string SolvePart1(string input)
        {
            char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
            var distance = FollowPath(input, 'r', waypoints);
            return distance.ToString();
        }

        public string SolvePart2(string input)
        {
            char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

            var longestPath = GetLongestPath(input, waypoints);

            var distance = FollowPath(longestPath, 'r', waypoints);


            return distance.ToString();
        }
    }
}
