using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class JumpStateGoTo
    {
        static void Main()
        {
           //Go to Statement

          Console.WriteLine("Enter valid age......");
        startloop:

          int age = Convert.ToInt32(Console.ReadLine());

           if (age > 0 && age < 120)
           {
                Console.WriteLine($"Age  is  {age}");
                goto startloop;
           }
          else
          {
               Console.WriteLine("Age is not valid ");
          }

            //continue statement

            Console.WriteLine("Numbers from 1 to 20 those divisible by 3:");

            for (int i = 1; i <= 20; i++)
            {
                if (i % 3 == 0)
                {
                    continue;
                }

                Console.WriteLine(i);
            }

            

        }
    }

}


    

        
