using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Greedy
{
    public struct Workshop
    {
        public string Name;
        public DateTime Start;
        public DateTime End;

        public Workshop(string name, DateTime start, DateTime end)
        {
            Name = name;
            Start = start;
            End = end;
        }

        public override string ToString()
        {
            return Name + " van " + Start.Hour + ":" + Start.Minute + " tot " + End.Hour + ":" + End.Minute;
        }
    }


    class Program
    {


        static List<Workshop> Greedy(List<Workshop> workshops)
        {
            workshops.Sort((element1,element2) => element1.End.CompareTo(element2.End));
            List<Workshop> chosen = new List<Workshop>();
            DateTime endLatest = new DateTime(2026,11,23,0,0,0);
            foreach (Workshop ws in workshops)
            {
                if (ws.Start >= endLatest)
                {
                    chosen.Add(ws);
                    endLatest = ws.End;
                }
            }

            return chosen;
        }

        static void Main(string[] args)
        {    
            List<Workshop> workshops = new List<Workshop>();
            workshops.Add(new Workshop("Excel", new DateTime(2026, 11, 23, 10, 0, 0), new DateTime(2026, 11, 23, 11, 0, 0)));
            workshops.Add(new Workshop("Python", new DateTime(2026, 11, 23, 11, 0, 0), new DateTime(2026, 11, 23, 11, 30, 0)));
            workshops.Add(new Workshop("Prompting", new DateTime(2026, 11, 23, 9, 0, 0), new DateTime(2026, 11, 23, 10, 30, 0)));
            workshops.Add(new Workshop("SQL", new DateTime(2026, 11, 23, 12, 0, 0), new DateTime(2026, 11, 23, 14, 30, 0)));
            workshops.Add(new Workshop("AI Ethics", new DateTime(2026, 11, 23, 14, 0, 0), new DateTime(2026, 11, 23, 15, 00, 0)));
            workshops.Add(new Workshop("C#", new DateTime(2026, 11, 23, 12, 0, 0), new DateTime(2026, 11, 23, 15, 00, 0)));
            workshops.Add(new Workshop("ML", new DateTime(2026, 11, 23, 10, 0, 0), new DateTime(2026, 11, 23, 11, 45, 0)));
            workshops.Add(new Workshop("Cooking", new DateTime(2026, 11, 23, 11, 0, 0), new DateTime(2026, 11, 23, 13, 00, 0)));
            workshops.Add(new Workshop("Drawing", new DateTime(2026, 11, 23, 17, 0, 0), new DateTime(2026, 11, 23, 18, 00, 0)));
            workshops.Add(new Workshop("Yoga", new DateTime(2026, 11, 23, 9, 0, 0), new DateTime(2026, 11, 23, 10, 00, 0)));


            foreach (Workshop ws in workshops)
            {
                Console.WriteLine(ws);
            }

            
            Console.WriteLine("GEKOZEN WORKSHOPS");

            foreach (Workshop ws in Greedy(workshops))
            {
                Console.WriteLine(ws);
            }

        }
    }
}