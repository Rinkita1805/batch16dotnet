using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class AlternateArray
    {
        static void Main()
        {

            int[] arr = { 10, 20, 30, 40, 50,60,70,80,90,100,111 };

            Console.WriteLine("Alternate elements in the array:");
            for (int i = 0; i < arr.Length; i += 2)
            {
                Console.WriteLine(arr[i]);
            }

        }
    }
}

