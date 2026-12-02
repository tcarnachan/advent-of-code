using System;
using System.IO;
using System.Linq;

namespace day1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] modules = File.ReadAllText("day1.txt").Split('\n').Select(n => int.Parse(n)).ToArray();
            int sum = 0;
            for(int i = 0; i < modules.Length; i++)
            {
                int msum = 0;
                modules[i] = modules[i] / 3 - 2;
                while(modules[i] > 0)
                {
                    msum += modules[i];
                    modules[i] = modules[i] / 3 - 2;
                }
                sum += msum;
            }
            Console.WriteLine(sum);
        }
    }
}
