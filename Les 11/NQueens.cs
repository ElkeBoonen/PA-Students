using System;

namespace PA
{
    class NQueens
    {
        char[,] board;
        int count;

        public NQueens(int n)
        {
            board = new char[n,n];
            count = n;
        }

        public void Solve(int row = 0)
        {
            if (row = count)
            {
                Console.WriteLine(this);
                return;
            }
            for (int i =0; i < count; i++)
            {
                if (IsSafe(row, i))
                {
                    
                }
            }
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                {
                    s += board[i,j] + " ";
                }
                s += "\n";
            }
            return s;
        }
    }
}
