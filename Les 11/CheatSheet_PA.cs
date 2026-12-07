#pragma warning disable 0219

// C# CHEATSHEET - samen te gebruiken met Program.cs in namespace PA
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;


namespace PA
{
    // 1. DATA TYPES
    public static class DataTypes
    {
        public static void Voorbeeld()
        {
            string s = "reference";
            bool b = true;
            char ch = 'a';
            byte by = 0x78;
            short sh = 54;
            int i = 540;
            long l = 5400;
            float f = 54.0F;
            double d = 54.0D;
            decimal m = 54.0M;
        }
    }

    // 2. ARRAYS
    public static class Arrays
    {
        public static void Voorbeeld()
        {
            int[] numArray = { 1903, 1907, 1910 };
            int[] leeg = new int[3];
            int[,] nums = { { 1907, 1990 }, { 1904, 1986 }, { 1910, 1980 } };   // 3 rijen, 2 kolommen

            Array.Sort(numArray);                    // oplopend
            Array.Sort(numArray, 0, 2);              // vanaf index 0, 2 elementen

            string[] values = { "Cary", "Gary", "Barbara" };
            string[] keys = { "Grant", "Cooper", "Stanwyck" };
            Array.Sort(keys, values);                // sorteer op keys, values schuiven mee

            Array.Copy(numArray, leeg, numArray.Length); // kopieer de waarden
            Array.Clear(numArray, 0, numArray.Length); // maak de oorspronkelijke array leeg
        }
    }

    // 3. STRINGS
    public static class Strings
    {
        public static void Voorbeeld()
        {
            int cmp = String.Compare("a", "b", true, new CultureInfo("en-US"));   // <0, 0, >0
            string str = "abcdef";
            int pos = str.IndexOf("cd", 0, str.Length);   // -1 als niet gevonden
            int laatste = str.LastIndexOf("c");
            string nieuw = str.Replace("abc", "xyz");

            char[] delim = { ' ', ',' };
            string w = "Kim, Joanna Leslie";
            string[] names = w.Split(delim, StringSplitOptions.RemoveEmptyEntries);   // 3 namen

            string s1 = str.Substring(2);            // "cdef"
            string s2 = str.Substring(3, 2);         // "de"

            string vowel = "aeiou";
            char[] c1 = vowel.ToCharArray();         // 5 klinkers
            char[] c2 = vowel.ToCharArray(2, 2);     // 'i', 'o'
        }
    }

    // 4. STRINGBUILDER
    public static class StringBuilders
    {
        public static void Voorbeeld()
        {
            decimal bmi = 22.2M;
            int wt = 168;
            StringBuilder sb = new StringBuilder("My weight is ");
            sb = sb.Append(wt);
            sb = sb.Append(" and my bmi is ").Append(bmi.ToString(CultureInfo.InvariantCulture));
            sb = sb.Replace("22.2", "22.4");
            string s = sb.ToString();
            sb.Length = 0;                           // leegmaken
            sb.Append("Xanadu");
        }
    }

    // 5. REGEX   + * ? \d \w \s [ ] [^ ] a|b
    public static class Regexen
    {
        public static void Voorbeeld()
        {
            string zipexp = @"\d{5}((-|\s)?\d{4})?$";
            string addr = "W.44th St, New York, NY 10017-0233";
            Match m = Regex.Match(addr, zipexp);
            Regex zipRegex = new Regex(zipexp);
            m = zipRegex.Match(addr);
            Console.WriteLine(m.Value);              // 10017-0233
        }
    }

    // 6. CONTROLESTRUCTUREN
    public static class Controle
    {
        public static void Voorbeeld()
        {
            string genre = "dvd";
            decimal price;
            switch (genre)
            {
                case "vhs": price = 10.00M; break;
                case "dvd": price = 16.00M; break;
                default:    price = 12.00M; break;
            }

            if (genre == "vhs") price = 10.00M;
            else if (genre == "dvd") price = 16.00M;
            else price = 12.00M;

            int ct = 0, tot = 0;
            while (ct < 8) { tot += ct; ct++; }
            do { tot += ct; ct++; } while (ct < 8);
            for (int i = 0; i < 8; i++) { tot += i; }

            int[] ages = { 27, 33, 44 };
            foreach (int age in ages) { tot += age; }
        }
    }

    // 7. KLASSEN: overerving, constructor, virtual/override, property, ref/out
    public class Apparel
    {
        protected decimal price;
        protected string vendorName;

        public Apparel(decimal p, string v) { price = p; vendorName = v; }

        public string VendorName
        {
            get { return vendorName; }
            set { vendorName = value; }
        }

        public virtual decimal GetPrice() { return price; }
    }

    public class Shirt : Apparel
    {
        public Shirt(decimal p, string v) : base(p, v) { }

        public override decimal GetPrice() { return price * 0.9M; }

        public static void GetFactor(ref string id, out int wt)
        {
            if (id == "gm") wt = 454; else wt = 1;
        }

        public static void Voorbeeld()
        {
            string id = "gm";
            int weight;
            GetFactor(ref id, out weight);
        }
    }

    // 8. STRUCT
    public struct Punt
    {
        public int X, Y;
        public Punt(int x, int y) { X = x; Y = y; }
    }

    // 9. ENUM
    public enum Fabric : int { cotton = 1, silk = 2, wool = 4, rayon = 8 }

    public static class Enums
    {
        public static void Voorbeeld()
        {
            int cotNum = (int)Fabric.cotton;                       // 1
            string cotName = Fabric.cotton.ToString();             // "cotton"
            string s = Enum.GetName(typeof(Fabric), 2);            // "silk"
            if (Enum.IsDefined(typeof(Fabric), "wool"))
            {
                Fabric woolFab = (Fabric)Enum.Parse(typeof(Fabric), "wool");
            }
        }
    }

    // 10. COLLECTIONS
    public static class Collections
    {
        public static void Voorbeeld()
        {
            List<int> lijst = new List<int> { 5, 2, 9 };
            lijst.Add(4);
            lijst.Insert(0, 1);
            lijst.Remove(9);
            lijst.RemoveAt(0);
            int el = lijst[0];
            int n = lijst.Count;
            bool zit = lijst.Contains(4);
            lijst.Sort();

            Dictionary<string, int> dict = new Dictionary<string, int>();
            dict.Add("a", 1);
            dict["b"] = 2;
            int w = dict["a"];
            bool heeft = dict.ContainsKey("a");
            int waarde;
            bool gevonden = dict.TryGetValue("c", out waarde);
            dict.Remove("b");
            foreach (KeyValuePair<string, int> kvp in dict)
                Console.WriteLine(kvp.Key + " " + kvp.Value);

            HashSet<int> set = new HashSet<int>();
            set.Add(3);
            bool bevat = set.Contains(3);
            set.Remove(3);

            Queue<int> q = new Queue<int>();
            q.Enqueue(1);
            int voor = q.Peek();
            int uit = q.Dequeue();

            Stack<int> st = new Stack<int>();
            st.Push(1);
            int top = st.Peek();
            int af = st.Pop();
        }
    }

    // 11. LINQ
    public static class Linq
    {
        public static void Voorbeeld()
        {
            int[] getallen = { 3, 7, 5, 5, 2 };
            int som = getallen.Sum();
            int max = getallen.Max();
            int min = getallen.Min();
            int aantal = getallen.Count(x => x > 3);
            bool iets = getallen.Any(x => x > 6);
            int eerste = getallen.First();
            int[] groot = getallen.Where(x => x > 3).ToArray();
            List<int> dubbel = getallen.Select(x => x * 2).ToList();
            int[] oplopend = getallen.OrderBy(x => x).ToArray();
            int[] aflopend = getallen.OrderByDescending(x => x).ToArray();
            int[] uniek = getallen.Distinct().ToArray();
        }
    }
}
