using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace day24
{
    class Program
    {   
        static List<char[,]> seenBoards = new List<char[,]>();
        static (int, int)[] adjArr = new (int, int)[]{(0,1),(1,0),(0,-1),(-1,0)};

        static void Main(string[] args)
        {
            char[,] curr = new char[5, 5];
            string[] lines = File.ReadAllLines("input.txt");
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 5; j++)
                    curr[i, j] = lines[i][j];
            }

            /* Part 1 */
            while(!Seen(curr))
            {
                seenBoards.Add(curr);

                char[,] next = new char[5, 5];
                for(int i = 0; i < 5; i++)
                {
                    for(int j = 0; j < 5; j++)
                    {
                        int adjCount = 0;
                        foreach(var dir in adjArr)
                        {
                            int it = i + dir.Item1, jt = j + dir.Item2;
                            if(it >= 0 && it < 5 && jt >= 0 && jt < 5 && curr[it, jt] == '#')
                                adjCount++;
                        }

                        if(curr[i, j] == '#')
                            next[i, j] = adjCount == 1 ? '#' : '.';
                        else
                            next[i, j] = (adjCount == 1 || adjCount == 2) ? '#' : '.';
                    }
                }
                curr = next;
            }

            long sum = 0;
            for(int i = 0, n = 1; i < 5; i++)
            {
                for(int j = 0; j < 5; j++, n *= 2)
                    sum += (curr[i, j] == '#') ? n : 0;
            }
            Console.WriteLine(sum);

            /* Part 2 */
            Dictionary<(int, int, int), char> board = new Dictionary<(int, int, int), char>();
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 5; j++)
                {
                    if(i == 2 && j == 2)
                        continue;
                    board[(i, j, 0)] = lines[i][j];
                }
            }

            for(int iter = 0, min = -1, max = 1; iter < 200; iter++, min--, max++)
            {
                // Increase recursion depth by 1
                for(int i = 0; i < 5; i++)
                {
                    for(int j = 0; j < 5; j++)
                    {
                        if(i == 2 && j == 2)
                            continue;
                        board[(i, j, min)] = '.';
                        board[(i, j, max)] = '.';
                    }
                }

                Dictionary<(int, int, int), char> next = new Dictionary<(int, int, int), char>();
                foreach(var cell in board)
                {
                    List<(int, int, int)> adj = GetAdj(cell.Key);

                    int count = adj.Count(c => board.ContainsKey(c) && board[c] == '#');
                    if(cell.Value == '#')
                        next[cell.Key] = count == 1 ? '#' : '.';
                    else
                        next[cell.Key] = (count == 1 || count == 2) ? '#' : '.';
                }
                board = next;
            }
            Console.WriteLine(board.Count(c => c.Value == '#'));
        }

        static List<(int, int, int)> GetAdj((int, int, int) pos)
        {
            List<(int, int, int)> adj = new List<(int, int, int)>();
            foreach(var dir in adjArr)
            {
                int it = pos.Item1 + dir.Item1, jt = pos.Item2 + dir.Item2;
                // Normal cell
                if(it >= 0 && it < 5 && jt >= 0 && jt < 5 && !(it == 2 && jt == 2))
                    adj.Add((it, jt, pos.Item3));
                // Recursive cell
                else
                {
                    // Go one layer down
                    if(it == 2 && jt == 2)
                    {
                        if(dir.Item1 == 0)
                        {
                            for(int i = 0; i < 5; i++)
                                adj.Add((i, dir.Item2 > 0 ? 0 : 4, pos.Item3 - 1));
                        }
                        else
                        {
                            for(int i = 0; i < 5; i++)
                                adj.Add((dir.Item1 > 0 ? 0 : 4, i, pos.Item3 - 1));
                        }
                    }
                    // Go one layer up
                    else
                    {
                        if(dir.Item1 == 0)
                            adj.Add((2, dir.Item2 > 0 ? 3 : 1, pos.Item3 + 1));
                        else
                            adj.Add((dir.Item1 > 0 ? 3 : 1, 2, pos.Item3 + 1));
                    }
                }
            }
            return adj;
        }

        static bool Seen(char[,] board)
        {
            foreach(char[,] b in seenBoards)
            {
                for(int i = 0; i < 5; i++)
                {
                    for(int j = 0; j < 5; j++)
                    {
                        if(board[i, j] != b[i, j])
                            goto next;
                    }
                }
                return true;
                next: ;
            }
            return false;
        }
    }
}
