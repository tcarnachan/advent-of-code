using System;
using System.IO;
using System.Linq;
//using System.Numerics;
using System.Collections.Generic;

namespace day10
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("input.txt");

            int[][] asteroids = new int[lines.Length][];
            for(int r = 0; r < lines.Length; r++)
            {
                string line = lines[r];
                asteroids[r] = Enumerable.Range(0, line.Length).Where(i => line[i] == '#').ToArray();
            }

            /* Part 1 */
            int max = 0;
            (int, int) best = (0, 0);
            for(int row = 0; row < asteroids.Length; row++)
            {
                for(int col = 0; col < asteroids[row].Length; col++)
                {
                    List<(double, (int, int))> gradients = new List<(double, (int, int))>();
                    for(int r = 0; r < asteroids.Length; r++)
                    {
                        for(int c = 0; c < asteroids[r].Length; c++)
                        {
                            if(r == row && c == col)    continue;

                            double dx = asteroids[r][c] - asteroids[row][col], dy = (r - row);
                            double gradient = dy / dx;
                            (int, int) dir = ((int)(dy / Math.Abs(dy)), (int)(dx / Math.Abs(dx)));
                            if(!gradients.Contains((gradient, dir)))
                                gradients.Add((gradient, dir));
                        }
                    }
                    if(gradients.Count > max)
                    {
                        max = gradients.Count;
                        best = (row, col);
                    }
                }
            }
            Console.WriteLine(max);
            Console.WriteLine($"({asteroids[best.Item1][best.Item2]}, {best.Item1})");

            /* Part 2 */
            // Can't be asked to write a class
            // angle, distance, position
            List<(double, double, int, int)> asteroidData = new List<(double, double, int, int)>();
            List<double> angles = new List<double>();
            for(int r = 0; r < asteroids.Length; r++)
            {
                for(int c = 0; c < asteroids[r].Length; c++)
                {
                    if(r == best.Item1 && c == best.Item2)    continue;

                    double dx = asteroids[r][c] - asteroids[best.Item1][best.Item2], dy = (r - best.Item1);
                    double gradient = dy / dx;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    double dot = -dy, det = dx;
                    double a = Math.Atan2(det, dot);
                    if(a < 0)
                        a = 2 * Math.PI + a;
                    asteroidData.Add((a, dist, asteroids[r][c], r));
                    if(!angles.Contains(a))
                        angles.Add(a);
                }
            }

            angles.Sort();
            for(int i = 0, count = 0; count <= 200; i++)
            {
                double a = angles[i % angles.Count];
                if(asteroidData.Count(ast => ast.Item1 == a) == 0)
                    continue;
                count++;

                var asteroid = asteroidData.Where(ast => ast.Item1 == a).ToList();
                asteroid.Sort((x, y) => x.Item2.CompareTo(y.Item2));
                if(count == 200)
                    Console.WriteLine($"{asteroid[0].Item3} {asteroid[0].Item4}");
            }
        }
    }
}
