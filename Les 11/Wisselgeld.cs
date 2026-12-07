using System;
using System.Collections.Generic;

namespace PA
{
    class Wisselgeld
    {
        int[] muntstukken = new int[]{1,3,4};
        int minCount;
        public string bestecombi = "";

        public void Solve(int getal)
        {
            minCount = Int32.MaxValue;
            Solve(getal, new List<int>());
        }


        private void Solve(int getal, List<int> stukken)
        {
            if (getal == 0)
            {
                Console.WriteLine(String.Join(" ", stukken));
                if (stukken.Count < minCount)
                {
                    minCount = stukken.Count;
                    bestecombi = String.Join(" ", stukken);
                }
            }

            foreach (int stuk in muntstukken)
            {
                if (getal - stuk >= 0)
                {
                    stukken.Add(stuk);
                    Solve(getal-stuk, stukken);
                    stukken.Remove(stuk);
                }
            }
        }
    }
}