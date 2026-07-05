using System;
using System.Collections.Generic;

namespace DelegatesEvent2.Classes
{
    public delegate bool NumberCondition(int number);
    public class NumberCon
    {
        public static bool IsPositiv(int number)
        {
            bool result = number > 0;
            //Console.Write("Число положительное");
            if (!result)
            {
                Console.Write(" НЕ положительное, ");
            }
            return result;
        }
        public static bool IsEven(int number)
        {
            bool result = number % 2 == 0;
            //Console.Write(" четное");
            if (!result)
            {
                Console.Write(" НЕ четное, ");
            }
            return result;

        }
        public static bool CheckNumber(int number, NumberCondition chain)
        {
            foreach (NumberCondition cond in chain.GetInvocationList())
            {
                if (!cond(number))
                {
                    return false;
                }
                
            }
            return true;
        }
    }
}
