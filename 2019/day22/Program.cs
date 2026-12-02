using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;

namespace day22
{
    class Program
    {
        static void Main(string[] args)
        {
            long N =     119315717514047;
            long iters = 101741582076661;
            iters = N - iters - 1;

            var initial = File.ReadAllLines("simplified.txt").Select(s => 
                s.Replace("deal into new stack", "s")
                .Replace("deal with increment", "i")
            ).ToArray();

            List<(string, BigInteger)> instructions = initial.Select(e => {
                string[] split = e.Split();
                if(e == "s")
                    return ("s", 0);
                return (split[0], BigInteger.Parse(split[1]));
            }).ToList();
            while(instructions.Count > 2)
            {
                for(int i = 0; i < instructions.Count - 1; i++)
                {
                    if (instructions[i].Item1 == "i" && instructions[i + 1].Item1 == "i")
                    {
                        instructions[i] = ("i", instructions[i].Item2 * instructions[i + 1].Item2);
                        instructions.RemoveAt(i + 1);
                        break;
                    }
                    else if (instructions[i].Item1 == "cut" && instructions[i + 1].Item1 == "cut")
                    {
                        instructions[i] = ("cut", (instructions[i].Item2 + instructions[i + 1].Item2));
                        instructions.RemoveAt(i + 1);
                        break;
                    }
                    else if(instructions[i].Item1 == "cut" && instructions[i + 1].Item1 == "i" && i > 0 && instructions[i - 1].Item1 == "i")
                    {
                        var temp = instructions[i];
                        instructions[i] = instructions[i + 1];
                        instructions[i + 1] = ("cut", (temp.Item2 * instructions[i + 1].Item2));
                        break;
                    }
                }
            }
            
            BigInteger r = instructions[0].Item2 % N;
            BigInteger a = -instructions[1].Item2 % N;
            BigInteger sum = (a * (BigInteger.ModPow(r, iters, N) - 1) * BigInteger.ModPow(r- 1, N - 2, N)) % N;
            sum = (sum + ((BigInteger.ModPow(r, iters, N) * 2020) % N)) % N;
            Console.WriteLine(sum);
        }
    }
}
