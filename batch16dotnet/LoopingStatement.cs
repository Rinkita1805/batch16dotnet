using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class LoopingStatement
    {
        static void Main()
        {
            // Looping (for, while, do while)
            Console.WriteLine("--- Looping Example: Checking Students ---");     
            
            // For Loop
            Console.WriteLine("Using FOR loop:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($" student {i} using FOR loop.");
            }

            // While Loop
            Console.WriteLine("Using WHILE loop:");
            int j = 1;
            while (j <= 10)
            {
                Console.WriteLine($" student {j} using WHILE loop.");
                j++;
            }

            // Do While Loop
            Console.WriteLine("Using DO-WHILE loop:");
            int k = 1;
            do
            {
                Console.WriteLine($"student {k} using DO-WHILE loop.");
                k++;
            } while (k <= 10);
          
        }
    }
}
  

