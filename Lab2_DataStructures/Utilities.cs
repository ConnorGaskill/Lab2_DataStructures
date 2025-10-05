using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_DataStructures
{
    public static class Utilities
    {
        public static string[] GenerateRandomNames(int count)
        {
            string[] namePool = new string[]
            {
            "Alice", "Bob", "Charlie", "Diana", "Ethan",
            "Fiona", "George", "Hannah", "Ian", "Julia",
            "Kevin", "Laura", "Mike", "Nina", "Oscar",
            "Paula", "Quinn", "Rachel", "Sam", "Tina"
            };

            Random rand = new Random();
            string[] result = new string[count];

            for (int i = 0; i < count; i++)
            {
                int index = rand.Next(namePool.Length);
                result[i] = namePool[index];
            }

            return result;
        }
        public static List<string> GenerateRandomNameList(int count)
        {
            string[] namePool = new string[]
            {
            "Alice", "Bob", "Charlie", "Diana", "Ethan",
            "Fiona", "George", "Hannah", "Ian", "Julia",
            "Kevin", "Laura", "Mike", "Nina", "Oscar",
            "Paula", "Quinn", "Rachel", "Sam", "Tina"
            };

            Random rand = new Random();
            List<string> result = new List<string>();

            for (int i = 0; i < count; i++)
            {
                int index = rand.Next(namePool.Length);
                result.Add(namePool[index]);
            }

            return result;
        }
        public static int[] GenerateRandomIntArray(int length, int minValue, int maxValue)
        {
            Random rand = new Random();
            int[] array = new int[length];

            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(minValue, maxValue);
            }

            return array;
        }
        public static List<int> GenerateRandomIntList(int length, int minValue, int maxValue)
        {
            Random rand = new Random();
            List<int> list = new List<int>();

            for (int i = 0; i < length; i++)
            {
                list.Add(rand.Next(minValue, maxValue));
            }

            return list;
        }

        public static void PrintArray<T>(T[] arr)
        {
            foreach (T item in arr)
                Console.WriteLine(item);
        }

        public static void PrintFirstAndLast10<T>(T[] arr)
        {
            if (arr.Length < 20)
            {
                PrintArray<T>(arr);
                return;
            }

            Console.WriteLine("First 10");

            for (int i = 0; i < 10;i++)
            {
                Console.WriteLine(arr[i]);
            }

            Console.WriteLine("Last 10");

            for (int i = arr.Length -1; i > arr.Length -11; i--)
            {
                Console.WriteLine(arr[i]);
            }

        }
    }
}
