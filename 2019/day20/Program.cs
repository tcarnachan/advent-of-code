using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;

namespace day20
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("input.txt");
            string alphabet = "QWERTYUIOPASDFGHJKLZXCVBNM";
            List<string[]> maze = new List<string[]>();
            int len = input[0].Length - 2;
            (int, int) start = (0, 0), end = (0, 0);
            Dictionary<string, (int, int)[]> portals = new Dictionary<string, (int, int)[]>();
            for(int i = 1; i < input.Length - 1; i++)
            {
                string[] line = new string[len];
                string inputLn = input[i];
                for(int j = 1; j <= len; j++)
                {
                    if(alphabet.Contains(inputLn[j]))
                    {
                        if(inputLn[j + 1] == '.')
                            line[j - 1] = inputLn[j - 1] + inputLn[j].ToString();
                        else if (inputLn[j - 1] == '.')
                            line[j - 1] = inputLn[j] + inputLn[j + 1].ToString();
                        else if(input[i - 1][j] == '.')
                            line[j - 1] = inputLn[j] + input[i + 1][j].ToString();
                        else if(input[i + 1][j] == '.')
                            line[j - 1] = input[i - 1][j] + inputLn[j].ToString();
                        else
                            line[j - 1] = " ";
                        
                        if(line[j - 1] == "AA")
                            start = (i - 1, j - 1);
                        else if(line[j - 1] == "ZZ")
                            end = (i - 1, j - 1);
                        // Update portals
                        else if(line[j - 1] != " ")
                        {
                            if(!portals.ContainsKey(line[j - 1]))
                            {
                                portals[line[j - 1]] = new (int, int)[2];
                                portals[line[j - 1]][0] = (i - 1, j - 1);
                            }
                            else
                                portals[line[j - 1]][1] = (i - 1, j - 1);
                        }
                    }
                    else
                        line[j - 1] = inputLn[j].ToString();
                }
                maze.Add(line);
            }

            (int, int)[] adj = { (0, 1), (0, -1), (1, 0), (-1, 0) };

            HashSet<(int, int)> visited = new HashSet<(int, int)>();
            List<(int, int)> prev = new List<(int, int)>();
            prev.Add(start);
            for(int count = -1; prev.Count > 0; count++)
            {
                List<(int, int)> curr = new List<(int, int)>();
                foreach((int, int) pos in prev)
                {
                    foreach((int, int) dir in adj)
                    {
                        (int, int) temp = pos;
                        temp.Item1 += dir.Item1;
                        temp.Item2 += dir.Item2;

                        if(temp.Item1 >= 0 && temp.Item1 < maze.Count && temp.Item2 >= 0 && temp.Item2 < len &&
                            !visited.Contains(temp) && maze[temp.Item1][temp.Item2] != "#" && maze[temp.Item1][temp.Item2] != " ")
                        {
                            // Jump if portal
                            temp.Item1 += dir.Item1;
                            temp.Item2 += dir.Item2;
                            if(temp.Item1 >= 0 && temp.Item1 < maze.Count && temp.Item2 >= 0 && temp.Item2 < len &&
                                portals.ContainsKey(maze[temp.Item1][temp.Item2]))
                            {
                                string val = maze[temp.Item1][temp.Item2];
                                if(portals[val][0] == temp)
                                    temp = portals[val][1];
                                else
                                    temp = portals[val][0];
                            }
                            else
                            {
                                temp.Item1 -= dir.Item1;
                                temp.Item2 -= dir.Item2;
                            }
                            visited.Add(temp);
                            curr.Add(temp);
                            if(temp == end)
                            {
                                Console.WriteLine(count);
                                return;
                            }
                        }
                    }
                }
                prev = curr;
            }
        }
    }
}
