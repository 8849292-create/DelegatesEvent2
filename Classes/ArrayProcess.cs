using System;
using System.Collections.Generic;

namespace DelegatesEvent2.Classes
{
    public class ArrayProcess
    {
        public static List<int> Filter(int[]array, Predicate<int> condition)
        {
            var result = new List<int>();
            foreach (var item in array)
            {
                if (condition(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        public static bool IsEven(int n) => n % 2 == 0;
        public static bool IsOdd(int n) => n % 2 != 0;
        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        public static bool IsFibonachi(int n)
        {
            int a = 0;
            int b = 1;
            while (b < n)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return n == 0 || b == n;
        }

    }
}
