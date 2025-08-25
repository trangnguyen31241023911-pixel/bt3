using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace control_flow___exercise_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ex01();
            Ex02();
            Ex03();
        }
        static void Ex01()
        {
            Console.WriteLine("Enter number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is even");
            }
            else
            {
                Console.WriteLine($"{num} is odd");
            }
        }
        static void Ex02()
        {
            Console.WriteLine("Enter a: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a: ");
            int c = Convert.ToInt32(Console.ReadLine());

            int largest;
            if (a>=b && a>=c)
            {
               largest = a;
            }
            else if(b>=a && b>=c) 
            {
                largest=b;
            }
            else
            {
                largest = c;
            }
            Console.WriteLine($"The largest number is {largest}");
        }
        static void Ex03()
        {
            Console.WriteLine("Enter x: ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter y: ");
            int y = Convert.ToInt32(Console.ReadLine());

            if (x > 0 && y > 0)
            {
                Console.WriteLine($"The coordinate point ({x}, {y}) lies in the First quadrant.");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine($"The coordinate point ({x}, {y}) lies in the Second quadrant.");
            }
            else if (x < 0 && y< 0)
            {
                Console.WriteLine($"The coordinate point ({x}, {y}) lies in the Third quadrant.");
            }
            else if (x > 0 && y< 0)
            {
                Console.WriteLine($"The coordinate point ({x}, {y}) lies in the Fourth quadrant.");
            }
            else if (x == 0 && y == 0)
            {
                Console.WriteLine($"The point lies at Origin");
            }
            else if (x == 0)
            {
                Console.WriteLine($"The point lies on Y-axis at (0,{y})");
            }
            else
            {
                Console.WriteLine($"The point lies on X-axis at (0,{y})");
            }
        }
    }
}
