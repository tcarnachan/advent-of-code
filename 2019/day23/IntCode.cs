using System;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;

namespace Computer
{
    public class IntCode
    {
        public delegate void OutputFunc(BigInteger i);
        private OutputFunc Output;

        private List<BigInteger> RAM = new List<BigInteger>();
        private BigInteger[] initialState;
        private int pc = 0, relBase = 0;
        public bool halted = false;

        private Queue<BigInteger> internalInput = new Queue<BigInteger>();
        public BigInteger prevOutput;

        public Instruction nextInstruction;

        public IntCode(BigInteger[] instructions, OutputFunc output = null)
        {
            RAM.AddRange(instructions);
            initialState = new BigInteger[instructions.Length];
            Array.Copy(instructions, initialState, instructions.Length);

            this.Output = output;
            nextInstruction = Helper.ParseInstruction(RAM, ref pc, relBase);
        }

        public BigInteger Run(bool runUntilOutput = false)
        {
            if(runUntilOutput)
            {
                while(Step() != 4 && !halted) continue;
                return prevOutput;
            }
            
            while(!halted) Step();
            return -1;
        }

        public int Step()
        {
            if(halted)
                return 99;

            Instruction inst = nextInstruction;

            switch(inst.instruction)
            {
                #region Arithmetic
                case 1:
                    RAM[inst.param[2]] = RAM[inst.param[0]] + RAM[inst.param[1]];
                    break;
                case 2:
                    RAM[inst.param[2]] = RAM[inst.param[0]] * RAM[inst.param[1]];
                    break;
                #endregion
                
                #region I/O
                case 3:
                    if(internalInput.Count > 0)
                        RAM[inst.param[0]] = internalInput.Dequeue();
                    else
                    {
                        Console.WriteLine("Enter a number: ");
                        RAM[inst.param[0]] = int.Parse(Console.ReadLine());
                    }
                    break;
                case 4:
                    prevOutput = RAM[inst.param[0]];
                    if(Output != null)
                        Output(prevOutput);
                    break;
                #endregion
                
                #region Jumping
                case 5:
                    if(RAM[inst.param[0]] != 0)
                        pc = (int)RAM[inst.param[1]];
                    break;
                case 6:
                    if(RAM[inst.param[0]] == 0)
                        pc = (int)RAM[inst.param[1]];
                    break;
                #endregion
                
                #region  Comparison
                case 7:
                    RAM[inst.param[2]] = RAM[inst.param[0]] < RAM[inst.param[1]] ? 1 : 0;
                    break;
                case 8:
                    RAM[inst.param[2]] = RAM[inst.param[0]] == RAM[inst.param[1]] ? 1 : 0;
                    break;
                #endregion

                #region Remaining
                case 9:
                    relBase += (int)RAM[inst.param[0]];
                    break;
                case 99:
                    halted = true;
                    break;
                #endregion
            }

            nextInstruction = Helper.ParseInstruction(RAM, ref pc, relBase);
            return inst.instruction;
        }

        public int InputCount
        {
            get { return internalInput.Count; }
        }

        public void AddInput(BigInteger inp)
        {
            internalInput.Enqueue(inp);
        }

        public void SetInput(BigInteger inp)
        {
            internalInput.Clear();
            internalInput.Enqueue(inp);
        }

        public void SetInput(List<int> inp)
        {
            foreach(int i in inp)
                internalInput.Enqueue(i);
        }

        public static void StandardOutput(BigInteger i)
        {
            Console.WriteLine(i);
        }

        public static void ASCIIOutput(BigInteger i)
        {
            if(i >= 0 && i < 128)
                Console.Write((char)i);
            else
                StandardOutput(i);
        }
    }
}