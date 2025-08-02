using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    class Calculator
    {
        
        public int Add(int a, int b)
        {
            return a + b;
        }

        
        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }

        
        public float Add(float a, float b)
        {
            return a + b;
        }

       
        public int Add(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }

    class StaticPolymorphism
    {
        static void Main()
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Add(int, int): " + calc.Add(10, 20));
            Console.WriteLine("Add(int, int, int): " + calc.Add(51, 10, 15));
            Console.WriteLine("Add(float, float): " + calc.Add(3.5f,5f));
            Console.WriteLine("Add(params int[]): " + calc.Add(1, 2, 3, 4, 5));
        }
    }

}