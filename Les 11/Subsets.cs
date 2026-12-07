using System;
using System.Collections.Generic;

namespace PA
{
    class Subsets
    {
        //subsets.Solve(new string[]{"A", "B", "C"});

        string[] string_array;

        public void Solve(string[] array)
        {
            string_array = array;
            Solve(0, new List<string>());
        }

        private void Solve(int index, List<string> list)
        {
            //Console.WriteLine("INDEX : " + index + " --> " + String.Join(" ", list));

            if (index == string_array.Length)
            {
                Console.WriteLine(String.Join(" ", list));
            }
            else
            {
                list.Add(string_array[index]);
                Solve(index+1, list);
                list.Remove(string_array[index]);
                Solve(index+1, list);
            }

        }
    }
}