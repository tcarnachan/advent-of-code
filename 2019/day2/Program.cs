using System;

namespace day2
{
    class Program
    {
        static void Main(string[] args)
        {
            int target = 19690720;

            for(int i = 0; i < 99; i++)
            {
                for(int j = 0; j < 99; j++)
                {
                    int[] input = { 1,i,j,3,1,1,2,3,1,3,4,3,1,5,0,3,2,1,10,19,1,19,6,23,2,23,13,27,1,27,5,31,2,31,10,35,1,9,35,39,1,39,9,43,2,9,43,47,1,5,47,51,2,13,51,55,1,55,9,59,2,6,59,63,1,63,5,67,1,10,67,71,1,71,10,75,2,75,13,79,2,79,13,83,1,5,83,87,1,87,6,91,2,91,13,95,1,5,95,99,1,99,2,103,1,103,6,0,99,2,14,0,0 };

                    bool halt = false;
                    for(int pc = 0; !halt; pc += 4)
                    {
                        switch(input[pc])
                        {
                            case 1:
                                input[input[pc + 3]] = input[input[pc + 1]] + input[input[pc + 2]];
                                break;
                            case 2:
                                input[input[pc + 3]] = input[input[pc + 1]] * input[input[pc + 2]];
                                break;
                            case 99:
                                halt = true;
                                break;
                        }
                    }

                    if(input[0] == target)
                    {
                        Console.WriteLine($"{i}, {j}");
                        return;
                    }
                }
            }
        }
    }
}
