using System;
using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public class Day3
    {
        int[] input;
        int msb;

        public Day3()
        {
            input = InputHelper.GetInput(3).Split().Map(Utils.FromBin);
            msb = 2 << (int)Math.Log(input.Max(), 2);
        }

        public int Part1()
        {
            int gamma = 0;

            for (int i = 1; i < msb; i <<= 1)
                gamma |= input.Count(s => (s & i) == 0) > input.Length / 2 ? 0 : i;

            return gamma * (~gamma & (msb - 1));
        }

        private (IGrouping<bool, int>, IGrouping<bool, int>) Group(List<int> list, int i)
        {
            var group = list.GroupBy(s => (s & i) == 0).OrderBy(s => s.Count());
            return (group.First(), group.Last());
        }

        public int Part2()
        {
            List<int> oxy = new List<int>(input);
            List<int> co2 = new List<int>(input);

            for (int i = msb >> 1; i > 0; i >>= 1)
            {
                var (t1, t2) = Group(oxy, i);
                oxy = (t1.Count() == t2.Count() && !t1.Key ? t1 : t2).ToList();

                (t1, t2) = Group(co2, i);
                co2 = (t1.Count() == t2.Count() && !t1.Key ? t2 : t1).ToList();
            }

            return oxy[0] * co2[0];
        }
    }
}
