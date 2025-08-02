using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class SmallestArray1
    {
        static void Main()
        {
            int[] arr = { 18,5,20,19,17,30,27,2,10,99,0 };

            int min = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];
            }

            Console.WriteLine("Smallest number in the array: " + min);
        }  
    }
}
