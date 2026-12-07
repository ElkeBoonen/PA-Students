using System;

namespace PA
{
    class NQueens
    {
        char[,] board;
        int count;
        public int teller = 0;

        public NQueens(int n)
        {
            board = new char[n,n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) board[i,j]='-';
            }
            count = n;
        }

        public bool IsSafe(int row, int col)
        {
            //verticaal boven row - col
            for (int i=0; i < row; i++) if (board[i, col]=='Q') return false;
            //diagonaal links
            for (int i = row-1, j = col-1; i >= 0 && j >=0; i--,j--) if (board[i, j]=='Q') return false;
            //diagonaal rechts
            for (int i = row-1, j = col+1; i >= 0 && j < count; i--,j++) if (board[i, j]=='Q') return false;

            return true;

        }

        public bool Solve(int row = 0)
        {
            //Console.WriteLine(this);

            if (row == count)
            {
                teller++;
                Console.WriteLine(this);
                return false; //zet op true als je de eerste oplossing wilt!!!
            }
            for (int col =0; col < count; col++)
            {
                if (IsSafe(row, col))
                {
                    board[row, col] = 'Q';
                    if (Solve(row+1)) return true;
                    board[row, col] = '-';
                }
            }
            return false;
        }


        /*public void Solve(int row = 0) //ook oplossing voor alles!
        {
            if (row == count)
            {
                teller++;
                Console.WriteLine(this);
            }
            for (int col =0; col < count; col++)
            {
                if (IsSafe(row, col))
                {
                    board[row, col] = 'Q';
                    Solve(row+1);
                    board[row, col] = '-';
                }
            }
        }*/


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
