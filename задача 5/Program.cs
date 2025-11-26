using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задача_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] j = {
                "ИльинПавел-разраб",
                "ЕгорКаральков-вебдиз",
                "АмирФаз-половник"
            };
            Console.WriteLine("Введите должность");
            string j2 = Console.ReadLine();
            var start1 = j.Where(b => b.Split('-')[1] == j2);
            foreach (var r in start1)
            {
                Console.WriteLine(r);
            }
            Console.WriteLine("Введите букву");
            string j3 = Console.ReadLine();
            var start = j.Where(b => b.StartsWith(j3));
            foreach (var r in start) 
            {
                Console.WriteLine(r);
            }
            Console.WriteLine("Сортировка");
            var star3 = j.OrderBy(e => e.Split('-')[0]);
            foreach (var r in star3) 
            {
                Console.WriteLine(r);
                    }
        }
    }
}
