using System;
using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public static class Utils
    {
        // Includes start, excludes end
        public static IEnumerable<int> Range(int end) => Enumerable.Range(0, end);
        public static IEnumerable<int> Range(int start, int end) => Enumerable.Range(start, end - start);

        // Having .ToArray or .ToList everywhere is annoying
        public static T[] Map<S, T>(this S[] s, Func<S, T> f) => s.Select(f).ToArray();
        public static List<T> Map<S, T>(this List<S> s, Func<S, T> f) => s.Select(f).ToList();

        public static int FromBin(this string s) => Convert.ToInt32(s, 2);
    }
}
