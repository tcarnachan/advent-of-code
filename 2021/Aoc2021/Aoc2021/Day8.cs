using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public class Day8
    {
        string[][] input;

        public Day8()
        {
            input = InputHelper.GetInput(8).SplitTwice("\n", " | ");
        }

        public int Part1()
        {
            int[] unique = new int[] { 2, 3, 4, 7 };
            return input.Sum(entry => entry[1].Split().Count(s => unique.Contains(s.Length)));
        }

        private string Sort(string s) => string.Concat(s.OrderBy(c => c));

        public int Part2()
        {
            int total = 0;

            foreach (string[] entry in input)
            {
                string[] signals = entry[0].Split().Map(Sort);
                string[] outputs = entry[1].Split().Map(Sort);

                string[] int2str = new string[10];

                int2str[1] = signals.Single(s => s.Length == 2);
                int2str[4] = signals.Single(s => s.Length == 4);
                int2str[7] = signals.Single(s => s.Length == 3);
                int2str[8] = signals.Single(s => s.Length == 7);

                // 2, 3, 5
                List<string> five_segs = signals.Where(s => s.Length == 5).ToList();
                int2str[3] = five_segs.Single(s => s.Intersect(int2str[1]).Count() == 2);
                five_segs.Remove(int2str[3]);
                char b = int2str[4].Except(int2str[3]).First();
                int2str[5] = five_segs.Single(s => s.Contains(b));
                five_segs.Remove(int2str[5]);
                int2str[2] = five_segs[0];

                // 0, 6, 9
                List<string> six_segs = signals.Where(s => s.Length == 6).ToList();
                char d = int2str[4].Except(int2str[1]).Intersect(int2str[3]).First();
                int2str[0] = six_segs.Single(s => !s.Contains(d));
                six_segs.Remove(int2str[0]);
                int2str[6] = six_segs.Single(s => s.Intersect(int2str[1]).Count() == 1);
                six_segs.Remove(int2str[6]);
                int2str[9] = six_segs[0];

                Dictionary<string, int> lookup = Utils.Range(int2str.Length).ToDictionary(i => int2str[i], i => i);

                int temp = 0;
                foreach (string s in outputs)
                    temp = temp * 10 + lookup[s];
                total += temp;
            }

            return total;
        }
    }
}
