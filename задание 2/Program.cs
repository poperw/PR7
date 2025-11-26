using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задание_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = { "apple", "banana", "orange", "grape", "watermelon", "kiwi" };
            string longest = words[0];
            for (int i = 1; i < words.Length; i++)
            {
                if (words[i].Length > longest.Length)
                {
                    longest = words[i];
                }
            }
            Console.WriteLine("Самая длинная строка: " + longest);
            Console.WriteLine($"Введите слово которое хотите найти:");
            int b = 0;
            string slova = Console.ReadLine();
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i] == slova)
                {
                    b = i;
                    Console.WriteLine($"Индекс слова({words[i]}) в массиве равен: {b}");
                    break;
                }
            }
            Console.WriteLine($"Введите букву которую хотите найти в словах массива:");
            string a = Console.ReadLine();
            for (int i = 0; i < words.Length; i++)
            {
                string c = words[i];
                if (c != " ")
                {
                    for (int j = 0; j < c.Length; j++)
                    {
                        string n = c[j].ToString();
                        if (c == a)
                        {
                            Console.Write(words[i] + " ");
                            break;
                        }
                    }
                }
            }
        }
    }
}
