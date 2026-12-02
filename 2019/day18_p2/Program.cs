using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

namespace day18_p2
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
        static int reqKeys;

        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("dead.txt");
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

            // Dead-end shrinking
            /*for(int i = 1; i < maze.GetLength(0) - 1; i++)
            {
                for(int j = 1; j < maze.GetLength(1) - 1; j++)
                {
                    if(maze[i, j] == '#' || possibleKeys.Contains(maze[i, j]))
                        continue;

                    bool deadEnd = true;   
                    int count = 0;
                    foreach((int, int) dir in adj)
                    {
                        int xt = i + dir.Item1;
                        int yt = j + dir.Item2;
                        while(maze[xt, yt] == '.')
                        {
                            xt += dir.Item1;
                            yt += dir.Item2;
                        }
                        if(possibleKeys.Contains(maze[xt, yt]))
                            deadEnd = false;
                        if(maze[xt, yt] == '#')
                            count++;
                    }
                    if(count == 3 && deadEnd)
                        maze[i, j] = '#';
                }
            }

            string res = "";
            for (int i = 0; i < maze.GetLength(0); i++)
            {
                for (int j = 0; j < maze.GetLength(1); j++)
                    res += maze[i, j];
                res += '\n';
            }
            File.WriteAllText("dead.txt", res);
            return;*/


            reqKeys = (int)Math.Pow(2, keys.Count) - 1;

            // Get distance from start to every key + any keys required, also distance from any key to any other key
            keys.AddRange(new char[] { '0', '1', '2', '3' });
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

            Stopwatch sw = Stopwatch.StartNew();
            Console.WriteLine(Score(0, '0', '1', '2', '3'));
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);
        }

        static Dictionary<(char, char, char, char, int), int> memo = new Dictionary<(char, char, char, char, int), int>();
        static int Score(int keys, params char[] qs)
        {
            // Collected all keys
            if(keys == reqKeys)
                return 0;
            
            // Seen before
            if(memo.ContainsKey((qs[0], qs[1], qs[2], qs[3], keys)))
                return memo[(qs[0], qs[1], qs[2], qs[3], keys)];
            
            int min = int.MaxValue;
            for(int i = 0; i < qs.Length; i++)
            {
                var reachable = distFromKeys[qs[i]].Where(kvp =>
                    //Don't already have this key
                    ((1 << possibleKeys.IndexOf(kvp.Key)) & keys) == 0 &&
                    // Have all the required keys
                    (kvp.Value.Item2 & keys) == kvp.Value.Item2);

                if(reachable.Count() == 0)
                    continue;

                int temp = reachable.Select(kvp => {
                    char[] cp = new char[qs.Length];
                    Array.Copy(qs, cp, qs.Length);
                    cp[i] = kvp.Key;
                    return Score(keys | (1 << possibleKeys.IndexOf(kvp.Key)), cp) + distFromKeys[qs[i]][kvp.Key].Item1;
                }).Min();
                if(temp < min)
                    min = temp;
            }

            memo[(qs[0], qs[1], qs[2], qs[3], keys)] = min;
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