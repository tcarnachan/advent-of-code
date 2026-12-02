using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace day6
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("day6.txt");
            Dictionary<string, string> orbits = new Dictionary<string, string>();
            foreach(string s in input)
            {
                string[] bodies = s.Split(')');
                orbits[bodies[1]] = bodies[0];
            }

            /* Part 1 */
            /*int totalOrbits = 0;
            foreach(string s in orbits.Keys)
            {
                string temp = s;
                while(temp != "COM")
                {
                    temp = orbits[temp];
                    totalOrbits++;
                }
            }
            Console.WriteLine(totalOrbits);*/

            /* Part 2 */
            HashSet<string> visited = new HashSet<string>();
            string start = "YOU";
            string target = orbits["SAN"];

            int dist = 0;
            List<string> prev = new List<string>();
            prev.Add(start);
            while(true)
            {
                List<string> curr = new List<string>();
                foreach(string s in prev)
                {
                    if(s != "COM" && !visited.Contains(orbits[s]))
                        curr.Add(orbits[s]);
                    foreach(string body in orbits.Keys.Where(p => orbits[p] == s))
                    {
                        if(!visited.Contains(orbits[body]))
                            curr.Add(body);
                    }
                    visited.Add(s);
                }

                if(curr.Contains(target))
                    break;
                prev = curr;
                dist++;
            }
            Console.WriteLine(dist);
        }
    }
}
