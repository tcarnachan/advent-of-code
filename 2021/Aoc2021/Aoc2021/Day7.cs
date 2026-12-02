using System;
using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public class Day7
    {
        int[] input;

        public Day7()
        {
            input = InputHelper.GetInput(7).SplitInts(',');
        }

        public int Part1()
        {
            return Utils.Range(input.Max()).Select(j => input.Sum(i => Math.Abs(i - j))).Min();
        }

        private int GetFuel(int i, int j)
        {
            int n = Math.Abs(i - j);
            return n * (n + 1) / 2;
        }

        public int Part2()
        {
            return Utils.Range(input.Max()).Select(j => input.Sum(i => GetFuel(i, j))).Min();
        }
    }
}
