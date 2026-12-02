namespace Aoc2021
{
    public class Day2
    {
        (string, int)[] input;

        public Day2()
        {
            input = InputHelper.GetInput(2).SplitTwice(delim2:' ').Map(s => (s[0], int.Parse(s[1])));
        }

        public int Part1()
        {
            int h = 0, d = 0;
            foreach((string dir, int mag) in input)
            {
                if (dir == "forward") h += mag;
                else if (dir == "down") d += mag;
                else if (dir == "up") d -= mag;
            }
            return h * d;
        }

        public int Part2()
        {
            int h = 0, d = 0, a = 0;
            foreach ((string dir, int mag) in input)
            {
                if (dir == "forward") (h, d) = (h + mag, d + mag * a);
                else if (dir == "down") a += mag;
                else if (dir == "up") a -= mag;
            }
            return h * d;
        }
    }
}
