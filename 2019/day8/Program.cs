using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

namespace day8
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = File.ReadAllText("input.txt");
            int width = 25, height = 6;
            List<string> layers = new List<string>();

            for(int i = 0; i < 100; i++)
            {
                layers.Add(input.Substring(0, width * height));
                input = input.Substring(width * height);
            }

            /* Part 1 */
            /*int fewest = int.MaxValue, res = 0;
            foreach(string layer in layers)
            {
                int count = layer.Count(c => c == '0');
                if(count < fewest)
                {
                    fewest = count;
                    res = layer.Count(c => c == '1') * layer.Count(c => c == '2');
                }
            }
            Console.WriteLine(res);*/

            /* Part 2 */
            /*char[] res = new char[width * height];
            for(int i = 0; i < width * height; i++)
            {
                res[i] = '2';
                foreach(string layer in layers)
                {
                    if(layer[i] == '2')
                        continue;
                    res[i] = layer[i];
                    break;
                }
            }
            
            for(int i = 0; i < width * height; i++)
            {
                if(i % width == 0)
                    Console.WriteLine();
                if(res[i] == '1')
                    Console.BackgroundColor = ConsoleColor.Black;
                else
                    Console.BackgroundColor = ConsoleColor.White;
                Console.Write(' ');
            }
            Console.WriteLine();*/

            /* Visualisation */
            /*char[] res = new char[width * height];
            for(int i = 0; i < width * height; i++)
            {
                res[i] = '2';
                foreach(string layer in layers)
                {
                    if(layer[i] == '2')
                        continue;
                    res[i] = layer[i];
                    break;
                }
            }*/
            char[] res = new char[width * height];
            for(int i = 0; i < res.Length; i++)
                res[i] = '2';
            Console.Clear();
            Console.CursorVisible = false;
            foreach(string layer in layers)
            {
                Console.SetCursorPosition(0, 0);
                for(int i = 0; i < width * height; i++)
                {
                    // Separate rows
                    if(i % width == 0)
                        Console.WriteLine();
                    // Update res
                    if(res[i] == '2')
                        res[i] = layer[i];
                    // Set colour
                    if(res[i] == '2')
                        Console.BackgroundColor = ConsoleColor.Gray;
                    else if (res[i] == '1')
                        Console.BackgroundColor = ConsoleColor.Black;
                    else
                        Console.BackgroundColor = ConsoleColor.White;
                    // Output
                    Console.Write(' ');
                    // Delay
                    Thread.Sleep(1);
                }
            }
        }
    }
}
