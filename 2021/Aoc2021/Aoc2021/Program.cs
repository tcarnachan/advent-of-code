using System;
using System.Diagnostics;

namespace Aoc2021
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            var day = new Day8();

            Stopwatch stopwatch = Stopwatch.StartNew();
            var res = day.Part1();
            stopwatch.Stop();
            Console.WriteLine($"Part1: {res}\nFound in {stopwatch.ElapsedMilliseconds}ms\n-----\n");

            stopwatch = Stopwatch.StartNew();
            var res2 = day.Part2();
            stopwatch.Stop();
            Console.WriteLine($"Part2: {res2}\nFound in {stopwatch.ElapsedMilliseconds}ms");
        }
    }
}
