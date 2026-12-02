using System;
using System.Numerics;
using System.Collections.Generic;

namespace Computer
{
    public static class Helper
    {
        // Maps operation to number of parameters
        static Dictionary<int, int> op2params = new Dictionary<int, int>()
        {
            // Add    Multiply   Input     Output
            { 1, 3 }, { 2, 3 }, { 3, 1 }, { 4, 1 },
            // Jump if true    Jump if false    Less than
            { 5, 2 },          { 6, 2 },        { 7, 3 },
            // Equals   Modify relative     Halt
            { 8, 3 },   { 9, 1 },          { 99, 0 }
        };

        public static Instruction ParseInstruction(List<BigInteger> RAM, ref int pc, int relBase)
        {
            string data = RAM[pc++].ToString();
            int instruction;
            if(data.Length > 2)
                instruction = int.Parse(data.Substring(data.Length - 2));
            else
                instruction = int.Parse(data);
            Instruction instructionData = new Instruction(instruction);

            string modes = "";
            if(data.Length > 2)
                modes = data.Substring(0, data.Length - 2);
            List<char> addrModes = new List<char>(modes);
            addrModes.Reverse();
            while(addrModes.Count < op2params[instruction])
                addrModes.Add('0');
            
            for(int i = 0; i < op2params[instruction]; i++, pc++)
            {
                int param;
                switch(addrModes[i])
                {
                    case '0':
                        param = (int)RAM[pc];
                        break;
                    case '1':
                        param = pc;
                        break;
                    case '2':
                        param = (int)RAM[pc] + relBase;
                        break;
                    default:
                        throw new Exception("Invalid addressing mode: " + addrModes[i]);
                }

                while(RAM.Count <= param)
                    RAM.Add(0);
                instructionData.param.Add(param);
            }

            return instructionData;
        }
    }

    public struct Instruction
    {
        public int instruction;
        public List<int> param; // Address of data

        public Instruction(int instruction)
        {
            this.instruction = instruction;
            param = new List<int>();
        }
    }
}