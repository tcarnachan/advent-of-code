using System.Linq;

namespace Aoc2021
{
    public class Day1
    {
        int[] input;

        public Day1()
        {
            input = InputHelper.GetInput(1).SplitInts();
        }

        private int Increases(int d) => Utils.Range(d, input.Length).Count(i => input[i] > input[i - d]);

        public int Part1() => Increases(1);

        public int Part2() => Increases(3);
    }
}
