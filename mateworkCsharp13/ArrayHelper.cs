using System;
using System.Collections.Generic;
using System.Text;

namespace mateworkCsharp13
{
    internal class ArrayHelper
    {
        public static void PrintReverse<T>(T[] arr)
        {
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        public static T GetFirstElement<T>(T[] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return default(T);
            }
            return arr[0];
        }

        public static T GetLastElement<T>(T[] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return default;
            }
            return arr[arr.Length - 1];
        }

        public static bool ContainsElement<T>(T[] arr, T value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (Equals(arr[i], value))
                {
                    return true;
                }
            }
            return false;
        }

        public static int CountElements<T>(T[] arr)
        {
            int count = 0;
            foreach (T item in arr)
            {
                count++;
            }
            return count;
        }

        public static int FindIndex<T>(T[] arr, T value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (Equals(arr[i], value))
                {
                    return i;
                }
            }
            return -1;
        }

        public static void Swap<T>(T[] arr, int index1, int index2)
        {
            if (index1 < 0 || index1 >= arr.Length || index2 < 0 || index2 >= arr.Length)
            {
                Console.WriteLine("Wrong index.");
                return;
            }

            T temp = arr[index1];
            arr[index1] = arr[index2];
            arr[index2] = temp;
        }
    }
}
