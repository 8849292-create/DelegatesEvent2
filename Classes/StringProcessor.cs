using System;

namespace DelegatesEvent2.Classes
{
    public delegate int StringProcessor(string text);
    public class StringProces
    {
        public static int CountVowels(string tetx)
        {
            int count = 0;
            string vowels = "аеиоуыэюяАЕИОУЫЭЮЯ";
            foreach(char v in vowels)
            {
                if (vowels.Contains(v)) count++;                
            }
            return count;
        }
        public static int CountConsonants(string tetx)
        {
            int count = 0;
            string consonant = "бвгджзйклмнпрстфхцчшщБВГДЖЗЙКЛМНПРСТФХЦЧШЩ";
            foreach (char v in consonant)
            {
                if (consonant.Contains(v)) count++;
            }
            return count;
        }
        public static int GetLength(string tetx)
        {
            return tetx.Length;
        }


    }
}
