using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace slozhenie
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c;
            Console.WriteLine("A: ");
            a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("B: ");
            b= Convert.ToInt32(Console.ReadLine());
            c = a + b;
            Console.WriteLine($"Сложение = {c}");
            Console.ReadKey();
        }
    }
}
