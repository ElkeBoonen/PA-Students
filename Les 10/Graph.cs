using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace PA
{
    class Graph
    {
        private Dictionary<string, Dictionary<string,int>> graph;

        public Graph()
        {
            graph = new Dictionary<string, Dictionary<string,int>>();
        }

        public void AddNode(string from, string to, int cost)
        {
            if (!graph.ContainsKey(from)) graph[from] = new Dictionary<string, int>();
            if (!graph.ContainsKey(to)) graph[to] = new Dictionary<string, int>();
            graph[to].Add(from, cost);
            graph[from].Add(to, cost);


        }


        public string Dijkstra(string start, string eind)
        {
            Dictionary<string, int> cost = new Dictionary<string,int>();
            foreach (var element in graph)
            {
                cost[element.Key] = Int32.MaxValue;
            }
            Dictionary<string, string> parent = new Dictionary<string, string>();
            List<string> visited = new List<string>();

            string next = start;
            cost[next] = 0;

            while (visited.Count != graph.Keys.Count) //kan niet met not connected graph!!!!
            {
                Console.WriteLine(next);
                visited.Add(next);
                foreach (var element in graph[next])
                {
                    int temp_cost = cost[next] + element.Value;
                    if (temp_cost < cost[element.Key]) 
                    {
                        cost[element.Key] = temp_cost;
                        parent[element.Key] = next;
                        Console.WriteLine("Nieuwe kost " + temp_cost + " voor " + element.Key);
                    }
                }

                var ordered = cost.OrderBy(x => x.Value);
                foreach (var element in cost)
                {
                    if (!visited.Contains(element.Key))
                    {
                        next = element.Key;
                        break;
                    }
                }
            }

            next = eind;
            string path = eind;
            while (next != start)
            {
                next = parent[next];
                path += " " + next;
            }

            return path;
        }



        public override string ToString()
        {
            string s = "";
            foreach (string key in graph.Keys)
            {
                s +=  "VAN " + key + " NAAR \n";
                foreach (var element in graph[key])
                {
                    s += " --> " + element.Key + " cost: " + element.Value + "\n"; 
                }
            }
            return s;
        }
        
    }
}
