using System.Linq;

namespace Aoc2021
{
    public class Day6
    {
        int[] input;

        public Day6()
        {
            input = InputHelper.GetInput(6).SplitInts(',');
        }

        private long Simulate(int days)
        {
            long[] fish = new long[9];
            for (int i = 0; i < 9; i++)
                fish[i] = input.Count(x => x == i);

            for (int ix = 0; ix < days; ix++)
                fish[(ix + 7) % 9] += fish[ix % 9];

            return fish.Sum();
        }

        public long Part1() => Simulate(80);

        public long Part2() => Simulate(256);
    }
}
