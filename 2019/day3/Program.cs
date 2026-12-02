using System;
using System.IO;
using System.Collections.Generic;

namespace day3
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("day3.txt");
            string[] first = lines[0].Split(',');
            string[] second = lines[1].Split(',');

            Dictionary<char, Func<(int, int), (int, int)>> dir = new Dictionary<char, Func<(int, int), (int, int)>>();
            dir['R'] = a => (a.Item1 + 1, a.Item2);
            dir['L'] = a => (a.Item1 - 1, a.Item2);
            dir['U'] = a => (a.Item1, a.Item2 + 1);
            dir['D'] = a => (a.Item1, a.Item2 - 1);

            Dictionary<(int, int), int> firstPath = new Dictionary<(int, int), int>();
            (int, int) pos = (0, 0);
            int dist = 0;

            foreach(string s in first)
            {
                for(int i = 0; i < int.Parse(s.Substring(1)); i++)
                {
                    pos = dir[s[0]](pos);
                    dist++;
                    if(!firstPath.ContainsKey(pos))
                            firstPath.Add(pos, dist);
                }
            }

            int minDist = int.MaxValue;
            pos = (0, 0);
            dist = 0;
            foreach(string s in second)
            {
                for(int i = 0; i < int.Parse(s.Substring(1)); i++)
                {
                    pos = dir[s[0]](pos);
                    dist++;
                    if(firstPath.ContainsKey(pos))
                    {
                        int currDist = dist + firstPath[pos];
                        if(currDist < minDist)
                            minDist = currDist;
                    }
                }
            }
            
            Console.WriteLine(minDist);
        }
    }
}
