using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProgramsC_
{
    public class FibonacciSeries
    {
        public static void PrintFibonacci(int n)
        {
            // Handle special cases
            if (n <= 0)
            {
                Console.WriteLine("Number of terms must be greater than zero.");
                return;
            }

            long first = 0, second = 1;

            Console.Write("Fibonacci Series: ");

            for (int i = 1; i <= n; i++)
            {
                Console.Write(first + (i < n ? " " : "")); // Print number with space except last
                long next = first + second;
                first = second;
                second = next;
            }
            Console.WriteLine();
        }

    }
}
