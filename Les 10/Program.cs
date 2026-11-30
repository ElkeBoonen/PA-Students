using System;
using System.IO;

namespace PA
{
    class Program
    {
        static void Main(string[] args)
        {
            Graph naarhuis = new Graph();
            naarhuis.AddNode("K", "M", 10);
            naarhuis.AddNode("K", "P", 2);
            naarhuis.AddNode("K", "S", 6);
            naarhuis.AddNode("P", "B", 7);
            naarhuis.AddNode("P", "S", 3);
            naarhuis.AddNode("S", "B", 2);
            naarhuis.AddNode("S", "M", 3);
            naarhuis.AddNode("B", "V", 2);
            naarhuis.AddNode("S", "V", 6);
            naarhuis.AddNode("V", "C", 3);
            naarhuis.AddNode("M", "C", 6);

            Console.WriteLine(naarhuis);

            Console.WriteLine(naarhuis.Dijkstra("K","C"));
            Console.WriteLine(naarhuis.Dijkstra("M","V"));


        }
    }
}
