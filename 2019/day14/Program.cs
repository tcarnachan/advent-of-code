using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;

namespace day14
{
    class Program
    {
        static List<Chemical> reactions = new List<Chemical>();

        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("input.txt");

            foreach(string line in input)
            {
                string[] l = line.Split("=>");
                string[] product = l[1].Substring(1).Split(' ');
                product[1] = product[1].Replace(" ", "");
                Chemical c = new Chemical(int.Parse(product[0]), product[1]);

                string[] reactants = l[0].Split(", ");
                foreach(string s in reactants)
                {
                    string[] components = s.Split(' ');
                    c.reactants.Add(components[1].Replace(" ", ""), int.Parse(components[0]));
                }

                reactions.Add(c);
            }
            
            /* Part 1 */
            Console.WriteLine(OreRequired(1));

            /* Part 2 */
            BigInteger req = BigInteger.Parse("1000000000000");
            BigInteger max = req;
            BigInteger min = max / OreRequired(1);
            while(max - min > 1)
            {
                BigInteger av = (min + max) / 2;
                if(OreRequired(av) <= req)
                    min = av;
                else
                    max = av;
            }
            Console.WriteLine(min);
        }

        static BigInteger OreRequired(BigInteger numFuel)
        {
            Dictionary<string, BigInteger> excess = new Dictionary<string, BigInteger>();
            excess["FUEL"] = -numFuel;
            
            while(!excess.All(c => c.Key == "ORE" || c.Value >= 0))
            {
                foreach(var c in excess)
                {
                    if(c.Key != "ORE" && c.Value < 0)
                    {
                        BigInteger debt = -c.Value;
                        Chemical chem = reactions.Single(r => r.name == c.Key);
                        Dictionary<string, int> react = chem.reactants;
                        BigInteger rep = (debt + chem.quantity - 1) / chem.quantity;
                        excess[c.Key] += rep * chem.quantity;
                        foreach(var req in chem.reactants.Keys)
                        {
                            if(!excess.ContainsKey(req))
                                excess[req] = 0;
                            excess[req] -= rep * chem.reactants[req];
                        }
                        break;
                    }
                }
            }
            return -excess["ORE"];
        }

        class Chemical
        {
            public int quantity;
            public string name;
            public int oreRequired = 0;
            public Dictionary<string, int> reactants = new Dictionary<string, int>();

            public Chemical(int qty, string chemName)
            {
                quantity = qty;
                name = chemName;
            }
        }
    }
}
