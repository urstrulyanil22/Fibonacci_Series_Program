using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fibonacci_Series_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
          

            Console.WriteLine("Enter the Number Fibonacci Number:");
            int n = int.Parse(Console.ReadLine());
            int first = 0, second = 1, next;

            Console.WriteLine("Fibonacci Series:");

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(first + "  ");

                next = first + second;
                first = second;
                second = next;
            }

            Console.ReadLine();

        }
    }
}
