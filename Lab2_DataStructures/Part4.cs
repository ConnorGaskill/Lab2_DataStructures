using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DataStructures
{
    public static class Part4
    {
        public static void InsertAtEndListVsArray(int size)
        {
            List<int> list = Utilities.GenerateRandomIntList(size, 1, 100);
            int[] array = Utilities.GenerateRandomIntArray(size, 1, 100);

            Stopwatch sw = Stopwatch.StartNew();

            TimeSpan listTime = Part3.AddToEndOfListTimeOnly(list, 101);

            Console.WriteLine($"List time: {listTime}");

            sw.Restart();

            TimeSpan arrayTime = Part1.InsertAtEndTimeOnly(array, 101);

            Console.WriteLine($"Array time: {arrayTime}");

            if (listTime > arrayTime)
            {
                Console.WriteLine($"Inserting at the end of the array was faster by {listTime - arrayTime}");

            }
            else
            {
                Console.WriteLine($"Inserting at the end of the list was faster by {arrayTime - listTime}");
            }

        }

        public static void InsertAtBeginningListVsArray(int size)
        {
            List<int> list = Utilities.GenerateRandomIntList(size, 1, 100);
            int[] array = Utilities.GenerateRandomIntArray(size, 1, 100);

            Stopwatch sw = Stopwatch.StartNew();

            TimeSpan listTime = Part3.AddIntToBeginningOfListTimeOnly(list, 99);

            Console.WriteLine($"List time: {listTime}");

            sw.Restart();

            TimeSpan arrayTime = Part1.InsertAtBeginningTimeOnly(array, 99);

            Console.WriteLine($"Array time: {arrayTime}");

            if (listTime > arrayTime)
            {
                Console.WriteLine($"Inserting at the beginning of the array was faster by {listTime - arrayTime}");

            }
            else
            {
                Console.WriteLine($"Inserting at the beginning of the list was faster by {arrayTime - listTime}");
            }

        }
    }
}
