using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задача_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] values =
        {
            1.5, 3.2, -0.4, 7.1, 2.8, 9.0, 4.4, 6.6, 5.5, -2.3,
            8.8, 1.1, 0.0, 3.3, 7.7
        };
            double min = values[0];
            double max = values[0];

            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < min)
                    min = values[i];

                if (values[i] > max)
                    max = values[i];
            }
            Console.WriteLine("Минимальный элемент: " + min);
            Console.WriteLine("Максимальный элемент: " + max);
            double diff = max - min;
            Console.WriteLine("Разность между макс и мин: " + diff);
            double sum = 0;
            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }
            double average = sum / values.Length;
            Console.WriteLine("Среднее арифметическое: " + average);
            Console.WriteLine("Элементы больше среднего:");
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] > average)
                {
                    Console.WriteLine(values[i]);
                }
            }
        }
    }
}
