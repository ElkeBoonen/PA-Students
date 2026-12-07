using System;

namespace PA
{
    class Program
    {
        static void Main(string[] args)
        {
            /*Recursion rec = new Recursion();
            rec.Mystery(3);
            rec.Mystery(2);*/

            NQueens nqueens = new NQueens(4);
            Console.WriteLine(nqueens);
            nqueens.Solve();

        }
    }
}
