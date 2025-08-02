using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class AverageArray
    {

        static void Main()
        {

            int[] numbers = { 10, 25, 30, 45, 50 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }

            double average = (double)sum / numbers.Length;

            Console.WriteLine("The average value of array elements is: " + average);
        }
            
    }   
}
