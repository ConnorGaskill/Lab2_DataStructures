using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DataStructures
{
    public class Part3
    {
        public static void AddNameToEndOfList(List<string> names, string newName)
        {
            Stopwatch sw = Stopwatch.StartNew();
            names.Add(newName);
            sw.Stop();

            Console.WriteLine($"{newName} added to list. Time taken: {sw.Elapsed}");

        }
        public static void AddNameToBeginningOfList(List<string> names, string newName)
        {
            Stopwatch sw = Stopwatch.StartNew();
            names.Insert(0, newName);
            sw.Stop();

            Console.WriteLine($"{newName} added to beginning of list. Time taken: {sw.Elapsed}");

        }
        public static void AddIntToBeginningOfList(List<int> ints, int newInt)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ints.Insert(0, newInt);
            sw.Stop();

            Console.WriteLine($"{newInt} added to beginning of list. Time taken: {sw.Elapsed}");

        }
        public static TimeSpan AddIntToBeginningOfListTimeOnly(List<int> ints, int newInt)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ints.Insert(0, newInt);

            return sw.Elapsed;

        }

        public static void AddIntToEndOfList(List<int> ints, int newInt)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ints.Add(newInt);
            sw.Stop();

            Console.WriteLine($"{newInt} added to list. Time taken: {sw.Elapsed}");

        }
        public static TimeSpan AddIntToEndOfListTimeOnly(List<int> ints, int newInt)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ints.Add(newInt);

            return sw.Elapsed;

        }
        public static void AddToEndOfList(List<int> nums, int newNum)
        {
            Stopwatch sw = Stopwatch.StartNew();
            nums.Add(newNum);
            sw.Stop();

            Console.WriteLine($"{newNum} added to list. Time taken: {sw.Elapsed}");

        }

        public static TimeSpan AddToEndOfListTimeOnly(List<string> names, string newName)
        {
            Stopwatch sw = Stopwatch.StartNew();
            names.Add(newName);
            sw.Stop();

            return sw.Elapsed;

        }
        public static TimeSpan AddToEndOfListTimeOnly(List<int> ints, int newInt)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ints.Add(newInt);
            sw.Stop();

            return sw.Elapsed;

        }

        public static void InsertInMiddleOfList(List<string> names, string newName)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int middleIndex = names.Count / 2;
            names.Insert(middleIndex, newName);

            sw.Stop();

            Console.WriteLine($"{newName} inserted at index {middleIndex}. Time taken: {sw.Elapsed}");

        }

        public static void RemoveFromEndOfList(List<string> names)
        {
            Stopwatch sw = Stopwatch.StartNew();

            string removedName = names.Last();

            names.RemoveAt(names.Count - 1);

            sw.Stop();

            Console.WriteLine($"{removedName} removed from the end of the list. Time taken: {sw.Elapsed}");

        }

        public static void RemoveFromMiddleOfList(List<string> names)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int middleIndex = names.Count / 2;

            string removedName = names[middleIndex];

            names.RemoveAt(middleIndex);

            sw.Stop();

            Console.WriteLine($"{removedName} removed at index {middleIndex}. Time taken: {sw.Elapsed}");

        }

        public static void SearchNameInList(List<string> names, string searchedName)
        {

            Stopwatch sw = Stopwatch.StartNew();
            bool found = names.Contains(searchedName);
            sw.Stop();

            if (found)
            {
                Console.WriteLine($"Name found. Time Taken {sw.Elapsed}");

            }
            else
            {
                Console.WriteLine($"Name not found. Time taken {sw.Elapsed}");
            } 
        }
    }
}
