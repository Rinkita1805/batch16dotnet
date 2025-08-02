using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class LargestInArray
    {
        static void Main()
        {
            int[] arr = { 55, 25, 76, 38, 12, 88, 7, 105, 60 };

            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            }

            Console.WriteLine("Largest number in the array: " + max);
            
        }
    }
}
