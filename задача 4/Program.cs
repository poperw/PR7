using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задача_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 0, 5, 0, 12, 7, 0, 3, 8, 0, 4 };
            int count = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                    count++;
            }
            int[] result = new int[count];
            int index = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                {
                    result[index] = numbers[i];
                    index++;
                }
            }
            Console.WriteLine("Массив без нулей:");
            for (int i = 0; i < result.Length; i++)
            {
                Console.Write(result[i] + " ");
            }
        }
    }
}
