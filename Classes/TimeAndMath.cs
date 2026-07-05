using System;
using System.Collections.Generic;

namespace DelegatesEvent2.Classes
{
    public class TimeAndMath
    {
        //метод Action
        public static void ShowTime() => Console.WriteLine($"Текущее время: {DateTime.Now:HH.mm.ss}");
        public static void ShowDate() => Console.WriteLine($"Текущей даты: {DateTime.Today:dd.MM.yyyy}");
        public static void ShowDayOfWeek() => Console.WriteLine($"Текущего дня недели: {DateTime.Now.DayOfWeek}");
        public static double CalculTrianglArea(double x, double y )
        {
            return 0.5 * x * y;
        }
        public static double CalculRectangllArea(double x, double y)
        {
            return x * y;
        }

        public static bool IsPositive(double x) => x > 0;
    }    

}
