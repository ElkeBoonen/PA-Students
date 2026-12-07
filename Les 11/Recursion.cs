using System;

namespace PA
{
    class Recursion
    {
        public void Mystery(int n, string s="")
        {
            if (n == 0)
            {
                Console.WriteLine(s);
                return;
            }
            Mystery(n-1, s + "A");
            Mystery(n-1, s + "B");
            Mystery(n-1, s + "C");
            Mystery(n-1, s + "D");

        }
    }
}
