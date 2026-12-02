using System;
using System.Linq;
using System.Diagnostics;

namespace day4
{
    class Program
    {
        static int min = 130254, max = 678275;

        static void Main(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            int count = 0;
            for(int i = min; i < max; i++)
            {
                if(Suits(i))
                    count++;
            }
            sw.Stop();
            Console.WriteLine(count);
            Console.WriteLine($"Execution took {sw.ElapsedMilliseconds}ms");
        }

        static bool Suits(int val)
        {
            string s = val.ToString();
            int prev = val % 10;
            while(val > 0)
            {
                val /= 10;
                int curr = val % 10;
                if(curr > prev)
                    return false;
                prev = curr;
            }
            for(int i = 0; i < 10; i++)
            {
                if(s.Count(c => (int)(c-'0') == i) == 2)
                    return true;
            }
            return false;
        }
    }
}
