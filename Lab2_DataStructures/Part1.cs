using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DataStructures
{
    public static class Part1
    {
        public static void GetIndex(int[] arr)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int index0 = arr[0];
            sw.Stop();

            Utilities.PrintFirstAndLast10(arr);

            Console.WriteLine($"Students at index 0 = {index0} Time taken {sw.Elapsed}");

        }

        public static void InsertAtBeginning(int[] arr, int insertValue)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int insertIndex = 0;

            int[] afterInsert = new int[arr.Length + 1];

            afterInsert[insertIndex] = insertValue;

            for (int i = 0; i < arr.Length; i++)
            {
                afterInsert[i + 1] = arr[i];
            }

            arr = afterInsert;

            Utilities.PrintFirstAndLast10(arr);

            sw.Stop();

            Console.WriteLine($"Insert {insertValue} at index 0 complete. Time taken: {sw.Elapsed}");
        }

        public static TimeSpan InsertAtBeginningTimeOnly(int[] arr, int insertValue)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int insertIndex = 0;

            int[] afterInsert = new int[arr.Length + 1];

            afterInsert[insertIndex] = insertValue;

            for (int i = 0; i < arr.Length; i++)
            {
                afterInsert[i + 1] = arr[i];
            }

            arr = afterInsert;

            return sw.Elapsed;

        }

        public static void InsertFromMiddle(int[] arr, int insertValue)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int insertIndex = 2;

            int[] afterInsert = new int[arr.Length + 1];

            for (int i = 0; i < insertIndex; i++)
            {
                afterInsert[i] = arr[i];
            }

            afterInsert[insertIndex] = insertValue;


            for (int i = insertIndex; i < arr.Length; i++)
            {
                afterInsert[i + 1] = arr[i];
            }

            arr = afterInsert;

            sw.Stop();

            Utilities.PrintFirstAndLast10(arr);

            Console.WriteLine($"Insert {insertValue} at {insertIndex} Complete. Time taken {sw.Elapsed}");

        }


        public static void InsertAtEnd(int[] arr, int insertValue)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int[] afterInsert = new int[arr.Length + 1];

            for (int i = 0; i < arr.Length; i++)
            {
                afterInsert[i] = arr[i];
            }

            afterInsert[afterInsert.Length - 1] = insertValue;

            arr = afterInsert;

            sw.Stop();

            Utilities.PrintFirstAndLast10(arr);

            Console.WriteLine($"Insert {insertValue} at {arr.Length} Complete. Time taken {sw.Elapsed}");

        }

        public static TimeSpan InsertAtEndTimeOnly(int[] arr, int insertValue)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int[] afterInsert = new int[arr.Length + 1];

            for (int i = 0; i < arr.Length; i++)
            {
                afterInsert[i] = arr[i];
            }

            afterInsert[afterInsert.Length - 1] = insertValue;

            arr = afterInsert;

            return sw.Elapsed;

        }

        public static void DeleteFromMiddle(int[] arr)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int deleteIndex = 3;
            int[] afterDelete = new int[arr.Length - 1];

            for (int i = 0; i < deleteIndex; i++)
            {
                afterDelete[i] = arr[i];
            }

            for (int i = deleteIndex; i < afterDelete.Length; i++)
            {
                afterDelete[i] = arr[i + 1];
            }

            sw.Stop();

            Utilities.PrintFirstAndLast10(arr);

            Console.WriteLine($"Index {deleteIndex} deletion Complete. Time taken {sw.Elapsed}");
        }
        
    }
}
