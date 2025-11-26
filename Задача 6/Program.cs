using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace Задача_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] mas = new int[30];
            Random r = new Random();
            for (int t = 0; t < mas.Length; t++)
            {
                mas[t] = r.Next(-100, 100);
            }
            for (int t = 0; t < mas.Length; t++)
            {
                Console.Write(mas[t] + " ");
            }
            int hott = -1000;
            int coldd = 1000;
            int hot = 1;
            int cold = 1;
            for (int week = 0; week < 4; week++)
            {
                int sumt = 0;
                for (int day = 0; day < 7; day++)
                {
                    int dayi = week * 7 + day;
                    if (dayi < mas.Length)
                    {
                        sumt += mas[dayi];
                    }
                }
                Console.WriteLine($"Неделя {week + 1} имеет среднею температуру {sumt / 7.0:F2}");
                if (sumt > hott)
                {
                    hott = sumt;
                    hot = week + 1;
                }
                if (sumt < coldd)
                {
                    coldd = sumt;
                    cold = week + 1;
                }
            }
            Console.WriteLine($"{hot} самая теплая неделя, средняя температура: {hott / 7.0:F2}");
            Console.WriteLine($"{cold} самая холодная нелделя, средняя температура:{coldd / 7.0:F2}");
            int sumtm = 0;
            for (int t = 0; t < mas.Length; t++)
            {
                sumtm += mas[t];
            }
            double sredt = sumtm / 30.0;
            Console.WriteLine($"Средняя температура за месяц: {sredt:F2}");
            Console.WriteLine("Все значение температур, которые превышают среднее значение за месяц:");
            for (int day = 0; day < mas.Length; day++)
            {
                if (mas[day] > sredt)
                {
                    Console.Write(mas[day] + " ");
                }
            }
            Console.WriteLine($"Группировка температур по диапазонам(мороз, холодно, тепло, жарко)");
            Console.WriteLine("Мороз: ");
            for (int day = 0; day < mas.Length; day++)
            {
                if (mas[day] < 0)
                {
                    Console.Write(mas[day] + " ");
                }
            }
            Console.WriteLine("Холодно: ");
            for (int day = 0; day < mas.Length; day++)
            {
                if (mas[day] >= 0 && mas[day] <= 10)
                {
                    Console.Write(mas[day] + " ");
                }
            }
            Console.WriteLine("Тепло: ");
            for (int day = 0; day < mas.Length; day++)
            {
                if (mas[day] >= 10 && mas[day] <= 20)
                {
                    Console.Write(mas[day] + " ");
                }
            }
            Console.WriteLine("Жарко: ");
            for (int day = 0; day < mas.Length; day++)
            {
                if (mas[day] > 20)
                {
                    Console.Write(mas[day] + " ");
                }
            }
        }
    }
}
