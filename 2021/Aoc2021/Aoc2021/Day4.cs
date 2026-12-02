using System.Linq;
using System.Collections.Generic;

namespace Aoc2021
{
    public class Day4
    {
        string[] input;
        int[] drawn;
        List<int[][]> boards = new List<int[][]>();

        public Day4()
        {
            input = InputHelper.GetInput(4).Split("\n\n");
            drawn = input[0].Split(',').Map(int.Parse);

            for(int i = 1; i < input.Length; i++)
                boards.Add(input[i].SplitTwiceInts(delim2: ' '));
        }

        bool HasWon(int[][] board)
        {
            if (board.Any(row => row.All(n => n < 0)))
                return true;
            for(int col = 0; col < board[0].Length; col++)
            {
                if (Utils.Range(board.Length).All(row => board[row][col] < 0))
                    return true;
            }
            return false;
        }

        int GetScore(int[][] board)
        {
            return board.Select(row => row.Where(i => i > 0).Sum()).Sum();
        }

        void UpdateBoard(int[][] board, int num)
        {
            foreach(int[] row in board)
            {
                for(int i = 0; i < row.Length; i++)
                {
                    if (row[i] == num)
                        row[i] = -row[i] - 1;
                }
            }
        }

        public int Part1()
        {
            foreach(int draw in drawn)
            {
                foreach(int[][] board in boards)
                {
                    UpdateBoard(board, draw);
                    if (HasWon(board))
                        return GetScore(board) * draw;
                }
            }
            return -1;
        }

        public int Part2()
        {
            foreach (int draw in drawn)
            {
                for(int i = 0; i < boards.Count; i++)
                {
                    int[][] board = boards[i];
                    UpdateBoard(board, draw);
                    if(HasWon(board))
                    {
                        if (boards.Count == 1)
                            return GetScore(board) * draw;
                        boards.Remove(board);
                        i--;
                    }
                }
            }
            return -1;
        }
    }
}
