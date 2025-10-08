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
            int a, b, add, sub, sqr;
            Console.WriteLine("A: ");
            a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("B: ");
            b= Convert.ToInt32(Console.ReadLine());
            add = a + b;
            Console.WriteLine($"Сложение = {add}");
            sub = a - b;
            Console.WriteLine($"Разность = {sub}");
            sqr = a*a;
            Console.WriteLine($"Квадрат = {sqr}");




            Console.ReadKey();
        }
    }
}
