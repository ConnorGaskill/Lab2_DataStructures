using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DataStructures
{
    public static class Part2
    {
        public static void NaiveAddToString(string names, int namesToAdd)
        {
            string[] randomNames = Utilities.GenerateRandomNames(namesToAdd);

            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < namesToAdd; i++) {

                names +=$", {randomNames[i]}";
            
            }

            sw.Stop();

            Console.WriteLine(names.Substring(0, Math.Min(80, names.Length)).TrimEnd(','));

            Console.WriteLine($"Names added naively. Time taken {sw.Elapsed}");

        }

        public static void StringBuilderAddToString(string names, int namesToAdd)
        {
            string[] randomNames = Utilities.GenerateRandomNames(namesToAdd);

            StringBuilder sb = new StringBuilder();

            Stopwatch sw = Stopwatch.StartNew();

            sb.Append(names);

            for (int i = 0; i < namesToAdd; i++)
            {

                sb.Append(", " + randomNames[i]);

            }

            names= sb.ToString();

            sw.Stop();

            Console.WriteLine(names.Substring(0, Math.Min(80, names.Length)).TrimEnd(','));

            Console.WriteLine($"Names added with StringBuilder. Time taken {sw.Elapsed}");
        }

        public static void CapitalizeFirstLetters(string str)
        {

            Stopwatch sw = Stopwatch.StartNew();

            string[] parts = str.Split(", ");
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                {
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1);
                }
            }

            str = string.Join(", ", parts);

            sw.Stop();

            Console.WriteLine($"Capitalization Complete. Time taken: {sw.Elapsed}");

            Console.WriteLine(str);
        }

    }

}
