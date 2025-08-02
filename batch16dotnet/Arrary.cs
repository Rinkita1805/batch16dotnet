using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class Arrary
    {
        static void Main()
        {
            //Sum Of Array 

            int[] array = { 1, 2, 3, 4, 5, 6, 7 };
            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {


                sum += array[i];
                

            }
                Console.WriteLine("The sum of array elements is: " + sum);



            
        }
    }
}
