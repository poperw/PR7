using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практическая_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 12, 7, 8, 3, 10, 4, 6, 9, 2 };
            int sum = 0;
            int evenCount = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
                if (numbers[i] % 2 == 0)
                {
                    evenCount++;
                }
            }
            double average = (double)sum / numbers.Length;
            Console.WriteLine("Сумма элементов: " + sum);
            Console.WriteLine("Среднее арифметическое: " + average);
            Console.WriteLine("Количество четных чисел: " + evenCount);
        }
    }
}
