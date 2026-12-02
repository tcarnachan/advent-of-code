using System;
using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public class Day5
    {
        List<((int, int), (int, int))> input = new List<((int, int), (int, int))>();

        public Day5()
        {
            string[][] tmp = InputHelper.GetInput(5).SplitTwice("\n", " -> ");

            foreach(string[] s in tmp)
            {
                int[] coord1 = s[0].SplitInts(',');
                int[] coord2 = s[1].SplitInts(',');
                input.Add(((coord1[0], coord1[1]), (coord2[0], coord2[1])));
            }
        }

        private int CountOverlaps(bool countDiagonals)
        {
            HashSet<(int, int)> visited = new HashSet<(int, int)>();
            HashSet<(int, int)> visited2 = new HashSet<(int, int)>();
            foreach (var line in input)
            {
                ((int x, int y) start, (int x, int y) end) = line;

                if (!countDiagonals && !(start.x == end.x || start.y == end.y)) continue;

                int dx = end.x.CompareTo(start.x);
                int dy = end.y.CompareTo(start.y);

                for (int x = start.x, y = start.y; !(x == end.x && y == end.y); x += dx, y += dy)
                {
                    if (!visited.Add((x, y)))
                        visited2.Add((x, y));
                }
                if (!visited.Add(end))
                    visited2.Add(end);
            }

            return visited2.Count();
        }

        public int Part1() => CountOverlaps(false);

        public int Part2() => CountOverlaps(true);
    }
}
