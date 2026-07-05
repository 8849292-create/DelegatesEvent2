
using System;
using System.Collections.Generic;
using System.Text;
using DelegatesEvent2.Classes;

namespace DelegatesEvent2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine(" \n======  завдання 1  =======");
            int[] numbers = { 1,25,4,36,8,59,7,6,4,52,0,9,8};
            Console.WriteLine("Исходный массив: " +string.Join(", ", numbers));

            var evens = ArrayProcess.Filter(numbers, ArrayProcess.IsEven);
            var odds = ArrayProcess.Filter(numbers,ArrayProcess.IsOdd);
            var prime = ArrayProcess.Filter(numbers, ArrayProcess.IsPrime);
            var isFib = ArrayProcess.Filter(numbers, ArrayProcess.IsFibonachi);

            Console.WriteLine("Четные: " + string.Join(", ", evens));
            Console.WriteLine("НЕчетные: " + string.Join(", ", odds));
            Console.WriteLine("Простые: " + string.Join(", ", prime));
            Console.WriteLine("Фибоначчи: " + string.Join(", ", isFib));
            Console.WriteLine(new string('-', 50));
            //==========================================

            Console.WriteLine("======  завдання 2  =======");
            Action showTime = TimeAndMath.ShowTime;
            Action showDate = TimeAndMath.ShowDate;
            Action showWekk = TimeAndMath.ShowDayOfWeek;

            showTime();
            showDate();
            showWekk();

            Func<double, double, double> trianglArea = TimeAndMath.CalculRectangllArea;
            Func<double, double, double> rectArea = TimeAndMath.CalculRectangllArea;

            double trArea = trianglArea(15, 2);
            double rcArea = rectArea(24, 2);

            Console.WriteLine($"Площадь треугольника(15,2): {trArea}");
            Console.WriteLine($"Площадь прямоугольника(24,2): {rcArea}");
            //-----
            Predicate<double> isPositive = TimeAndMath.IsPositive;
            if(isPositive.Invoke(15) && isPositive.Invoke(5))
            {
                Console.WriteLine("Данные корректны");
            }
            Console.WriteLine(new string('-', 50));
            //==========================================

            Console.WriteLine("======  завдання 3  =======");
            var card = new CreditCard(
                numberncard: "1234-4567-7894-1234",
                onwer: "Сергей",
                startEndDate: DateTime.Now.AddYears(3),
                pin: 1111,
                credilimit: 5000,
                balance: 2000
                );
            Console.WriteLine($"Баланс карты: {card.Balance}, Лимит: {card.CrediLimit}");

            // события
            //пополнение
            card.AccountReplenished += () =>
            CreditCard.PrintEvent("ПОПОЛНЕННИЕ СЧЕТА", "счет пополнен", ConsoleColor.Green);

            card.MoneySpent+=() =>
            CreditCard.PrintEvent("ТРАТА СРЕДСТ", "Деньги списаны", ConsoleColor.Yellow);

            card.CreditFundsStarted += () =>
            CreditCard.PrintEvent("ИСПОЛЬЗОВАНИЕ КРЕДИТА", $"Использование кредитных средств (Баланс: {card.Balance})", ConsoleColor.Red);
                
            card.TargetAmountReached += () =>                
            CreditCard.PrintEvent("ЛИМИТ", $"Достигнут лимит. Текущий баланс: {card.Balance}", ConsoleColor.Magenta);
                       
            card.PinChanged += () =>
            CreditCard.PrintEvent("СМЕНА PIN-cod", "PIN-код изменен",ConsoleColor.White);
            Console.WriteLine(new string('-', 50));
            //----------------------
            Console.WriteLine("\n[USER] Пополнение счета (1000)...");
            card.Deposit(1000);

            Console.WriteLine("[USER] Проверяем...");
            card.CheckAmount(600);


            Console.WriteLine("[USER] Тратим деньги(700)...");
            card.Spend(700);

            Console.WriteLine("[USER] Проверяем... ");
            card.CheckAmount(2000);

            Console.WriteLine("PIN-код изменен(8789)");
            card.ChangePin(8789);
            Console.WriteLine(new string('-', 50));
            //==========================================

            Console.WriteLine("======  завдання 4  =======");
            string text = "Привет, мир! Простое сообщение!";
            StringProcessor countVolw = StringProces.CountVowels;
            StringProcessor countCon = StringProces.CountConsonants;
            StringProcessor lengthWord = StringProces.GetLength;

            int volwes = countVolw(text);
            int consonat= countCon(text);
            int lengt = lengthWord(text);

            Console.WriteLine($"Строка: {text}");
            Console.WriteLine($"Кол-во гласных: {volwes}");
            Console.WriteLine($"Кол-во гласных: {consonat}");
            Console.WriteLine($"Длина строки: {lengt}");
            Console.WriteLine(new string('-', 50));
            //==========================================

            Console.WriteLine("======  завдання 5  =======");
            string message = "Простое текстовое сообщение!";

            MessageHandler Hand = MessageHand.WriteToConsole;
            Hand += MessageHand.WriteToFile;

            Hand(message);
            Console.WriteLine("Сообщеие на экране и в файле \"text.txt\"");
            Console.WriteLine(new string('-', 50));
            //==========================================

            Console.WriteLine("======  завдання 6  =======");
            int[] numberchek = { 10, -5, 7, 0, 8, 9, 85, 7, 6, 3, 2, 1, 47 };
            Console.WriteLine("Исходный массив: " + string.Join(", ", numberchek));

            NumberCondition numberCondition = NumberCon.IsPositiv;
            numberCondition += NumberCon.IsEven;

            foreach(var num in numberchek) {
                Console.Write($"Число {num}: ");
                if (NumberCon.CheckNumber(num, numberCondition))
                {
                    Console.WriteLine(" прошло проверку");
                }
                else
                {
                    Console.WriteLine(" не прошло проверку");
                }
            }
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("Hello, World!");
        }
    }
}
