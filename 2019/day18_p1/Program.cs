using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace day18_p1
{
    class Program
    {
        static char[,] maze;
        static char Get((int, int) pos) => maze[pos.Item1, pos.Item2];
        static (int, int) Get(char uniqueChar)
        {
            for(int i = 0; i < maze.GetLength(0); i++)
            {
                for(int j = 0; j < maze.GetLength(1); j++)
                {
                    if(Get((i, j)) == uniqueChar)
                        return (i, j);
                }
            }
            return (0, 0);
        }
        static (int, int)[] adj = { (0, 1), (1, 0), (0, -1), (-1, 0) };
        static string doors = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        static string possibleKeys = doors.ToLower();
        static Dictionary<char, Dictionary<char, (int, int)>> distFromKeys = new Dictionary<char, Dictionary<char, (int, int)>>();

        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("input.txt");
            List<char> keys = new List<char>();
            maze = new char[input.Length, input[0].Length];
            for(int i = 0; i < input.Length; i++)
            {
                string inp = input[i];
                for(int j = 0; j < inp.Length; j++)
                {
                    maze[i, j] = inp[j];
                    if(possibleKeys.Contains(inp[j]))
                        keys.Add(inp[j]);
                }
            }

            // Get distance from start to every key + any keys required, also distance from any key to any other key
            keys.Add('@');
            foreach(char k in keys)
            {
                (int, int) start = Get(k);
                List<KeyData> reachable = Required(start.Item1, start.Item2);
                distFromKeys[k] = new Dictionary<char, (int, int)>();
                foreach(KeyData kd in reachable)
                {
                    if(kd.val != k)
                        distFromKeys[k][kd.val] = (kd.steps, kd.req);
                }
            }

            Console.WriteLine(Score('@', 0));
        }

        static Dictionary<(char, int), int> memo = new Dictionary<(char, int), int>();
        static int Score(char curr, int keys)
        {
            if(memo.ContainsKey((curr, keys)))
                return memo[(curr, keys)];
            
            var reachable = distFromKeys[curr].Where(kvp =>
                //Don't already have this key
                ((1 << possibleKeys.IndexOf(kvp.Key)) & keys) == 0 &&
                // Have all the required keys
                (kvp.Value.Item2 & keys) == kvp.Value.Item2);
            // Collected all keys
            if(reachable.Count() == 0)
            {
                memo[(curr, keys)] = 0;
                return 0;
            }

            int min = reachable.Select(kvp =>
                // Distance from this key to the next keys with this key
                Score(kvp.Key, keys | (1 << possibleKeys.IndexOf(kvp.Key)))
                // Add the distance to get to this key
                + distFromKeys[curr][kvp.Key].Item1).Min();
            memo[(curr, keys)] = min;
            return min;
        }

        static List<KeyData> Required(int x, int y)
        {
            HashSet<(int, int)> visited = new HashSet<(int, int)>();
            List<(int, int, int)> toVisit = new List<(int, int, int)>();
            toVisit.Add((x, y, 0));

            List<KeyData> reachable = new List<KeyData>();
            
            for(int count = 1; toVisit.Count > 0; count++)
            {
                List<(int, int, int)> nextVisit = new List<(int, int, int)>();
                foreach(var curr in toVisit)
                {
                    foreach(var a in adj)
                    {
                        (int, int, int) temp = curr;
                        temp.Item1 += a.Item1;
                        temp.Item2 += a.Item2;

                        if(temp.Item1 >= 0 && temp.Item1 < maze.GetLength(0) && temp.Item2 >= 0 &&
                            temp.Item2 < maze.GetLength(1) && !visited.Contains((temp.Item1, temp.Item2)))
                        {
                            char ch = Get((temp.Item1, temp.Item2));
                            if(ch == '#')
                                continue;
                            if(possibleKeys.Contains(ch))
                                reachable.Add(new KeyData { val = ch, steps = count, req = temp.Item3 });
                            else if (doors.Contains(ch))
                                temp.Item3 |= (1 << doors.IndexOf(ch));

                            nextVisit.Add(temp);
                            visited.Add((temp.Item1, temp.Item2));
                        }
                    }
                }
                toVisit = nextVisit;
            }
            return reachable;
        }
    }

    struct KeyData
    {
        public char val;
        public int steps, req;
    }
}