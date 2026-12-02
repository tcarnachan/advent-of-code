using System;
using System.IO;
using System.Net;

namespace Aoc2021
{
    public static class InputHelper
    {
        public static string GetInput(int day)
        {
            string filename = $"day{day}.txt", input;
            if (!File.Exists(filename))
            {
                WebClient client = new WebClient();
                client.Headers.Add(HttpRequestHeader.Cookie, "session=53616c7465645f5f16979572bb21099a0a2d52c4b4c523171e15132b902d5018f39b6161357a414aa9ebd90b72558696d4159b99d07bb41409b9c52332edfdfb");
                input = client.DownloadString($"https://adventofcode.com/2021/day/{day}/input").TrimEnd('\n');
                File.WriteAllText(filename, input);
            }
            else
            {
                input = File.ReadAllText(filename);
            }
            return input;
        }

        public static string[] Split(this string s, string delim, bool removeEmpty = false)
        {
            return s.Split(new string[] { delim },
                removeEmpty ? StringSplitOptions.RemoveEmptyEntries : StringSplitOptions.None);
        }

        public static string[][] SplitTwice(this string s, char delim1 = '\n', char delim2 = '\n')
            => s.SplitNonEmpty(delim1).Map(str => str.SplitNonEmpty(delim2));

        public static string[][] SplitTwice(this string s, string delim1, string delim2)
            => s.Split(delim1).Map(str => str.Split(delim2));

        public static int[][] SplitTwiceInts(this string s, char delim1 = '\n', char delim2 = '\n')
            => s.SplitNonEmpty(delim1).Map(str => str.SplitInts(delim2));

        public static int[] SplitInts(this string s, char delim = '\n')
        {
            return s.SplitNonEmpty(delim).Map(int.Parse);
        }

        // Split a string and remove empty entries
        private static string[] SplitNonEmpty(this string s, char delim)
            => s.Split(new char[] { delim }, StringSplitOptions.RemoveEmptyEntries);
    }
}
