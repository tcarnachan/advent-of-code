using System;
using System.Linq;
using System.Collections.Generic;

namespace day16
{
    class Program
    {
        static void Main(string[] args)
        {
            /* Part 1 */
            string input = "59709511599794439805414014219880358445064269099345553494818286560304063399998657801629526113732466767578373307474609375929817361595469200826872565688108197109235040815426214109531925822745223338550232315662686923864318114370485155264844201080947518854684797571383091421294624331652208294087891792537136754322020911070917298783639755047408644387571604201164859259810557018398847239752708232169701196560341721916475238073458804201344527868552819678854931434638430059601039507016639454054034562680193879342212848230089775870308946301489595646123293699890239353150457214490749319019572887046296522891429720825181513685763060659768372996371503017206185697";
            int[] basePattern = "0 1 0 -1".Split().Select(i => int.Parse(i)).ToArray();
            string output = input;

            List<int[]> patterns = new List<int[]>();
            for(int i = 1; i <= input.Length; i++)
            {
                List<int> weights = new List<int>();
                for(int j = 0; input.Length >= weights.Count; j++)
                {
                    for(int _ = 0; _ < i && input.Length >= weights.Count; _++)
                        weights.Add(basePattern[j % basePattern.Length]);
                }
                weights.RemoveAt(0);
                patterns.Add(weights.ToArray());
            }

            for(int phase = 0; phase < 100; phase++)
            {
                string tempStr = "";
                for(int i = 1; i <= input.Length; i++)
                {
                    int temp = 0;
                    int[] weights = patterns[i - 1];
                    if(i <= input.Length / 2)
                    {
                        for(int j = i - 1; j < input.Length; j++)
                            temp += (int)(output[j] - '0') * weights[j];
                    }
                    else
                    {
                        for(int j = i - 1; j < input.Length; j++)
                            temp += (int)(output[j] - '0');
                    }
                    tempStr += temp.ToString().Last();
                }
                output = tempStr;
            }

            Console.WriteLine(output.Substring(0, 8));

            /* Part 2 */
            // Stolen from reddit: https://www.reddit.com/r/adventofcode/comments/ebf5cy/2019_day_16_part_2_understanding_how_to_come_up/fb4a34p?utm_source=share&utm_medium=web2x
            int offset = int.Parse(input.Substring(0, 7));
            int size = 10000 * input.Length - offset;
            int[] res = new int[size];
            for(int i = 0; i < size; i++)
                res[i] = (int)(input[offset++ % input.Length] - '0');
            for(int phase = 0; phase < 100; phase++)
            {
                for (int i = size - 2; i >= 0; i--)
                    res[i] = (res[i] + res[i + 1]) % 10;
            }
            Console.WriteLine(string.Join("", res).Substring(0, 8));
        }
    }
}
