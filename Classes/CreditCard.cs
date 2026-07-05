using System;

namespace DelegatesEvent2.Classes
{
    public class CreditCard
    {
        public string NumberCard {  get; set; }
        public string Onwer { get; set; }
        public DateTime StartEndDate { get; set; }
        public int Pin {  get; private set; }
        public decimal CrediLimit { get; set; }
        public decimal Balance { get; private set; }

        public CreditCard(string numberncard, string onwer, DateTime startEndDate,
                          int pin, decimal credilimit, decimal balance) 
        { 
            NumberCard = numberncard;
            Onwer = onwer;
            StartEndDate = startEndDate;
            Pin = pin;
            CrediLimit = credilimit;
            Balance = balance;
        }
        public event Action AccountReplenished;
        public event Action MoneySpent;
        public event Action CreditFundsStarted;
        public event Action TargetAmountReached;
        public event Action PinChanged;

        public void Deposit(decimal amount)
        {
            Balance += amount;
            AccountReplenished?.Invoke();
        }
        public void Spend(decimal amount)
        {
            decimal previousBalance = Balance;
            if (Balance >= amount)
            {
                Balance -= amount;
                MoneySpent?.Invoke();
            }
            else if (Balance + CrediLimit >= amount)
            {
                Balance -= amount;
                MoneySpent?.Invoke();
                if (Balance < 0 && previousBalance >= 0) 
                {
                    CreditFundsStarted?.Invoke();
                }                
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
            }  
        }
        public void CheckAmount(decimal target)
        {
            if(Balance>=target)
            {
                TargetAmountReached?.Invoke();
            }
        }
        public void ChangePin(int newpin)
        {
            Pin = newpin;
            PinChanged?.Invoke();
        }
        public static void PrintEvent(string title, string message, ConsoleColor color)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            Console.ForegroundColor = color;
            Console.WriteLine($"\n >>> [{time}]  [{title}] <<<");
            Console.WriteLine(">>> {0}", message);
            Console.ResetColor();
            Console.WriteLine();
        }

    }
}
