using System;

namespace DelegatesEvent2.Classes
{
    public delegate void MessageHandler(string msg);
    public class MessageHand
    {
        public static void WriteToConsole(string msg)
        {
            Console.WriteLine("Текст в консоли: " + msg);
        }
        public static void WriteToFile(string msg)
        {
            string filePath = "text.txt";
            File.AppendAllText(filePath, msg + Environment.NewLine);
            Console.WriteLine($"Текст добавлен в  {filePath}");
        }
    }
}
