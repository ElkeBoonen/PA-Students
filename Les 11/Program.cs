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

            NQueens nqueens = new NQueens(6);
            nqueens.Solve();
            Console.WriteLine(nqueens);
            Console.WriteLine(nqueens.teller);

            Wisselgeld geld = new Wisselgeld();
            geld.Solve(6);

            Console.WriteLine("BESTE COMBI : " + geld.bestecombi);

            Subsets subsets = new Subsets();
            subsets.Solve(new string[]{"A", "B", "C"});

        }
    }
}
