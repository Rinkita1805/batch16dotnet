using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class JampingStatement
    {
        //For Each Loop 
        static void Main()
        {
            string[] Brands = {"Samsung","Iphone","Oneplus","Vivo","Oppo","Realme","Readme","Xiaomi", "Google","Motorola"," Nokia", "Huawei","Honor", "POCO"," iQOO", "Infinix","Nothing" };

            foreach (string mobile in Brands)
            {
                Console.WriteLine("The Brand Name is......." + mobile);
            }

            //continue statement         
           
                int sum = 0;
                while (true)
                {
                     
                    Console.Write("Enter a number (negative to stop): ");

                    int number = Convert.ToInt32(Console.ReadLine());

                    if (number < 0)
                    {
                        break; // exit loop
                    }
                    else 
                    {
                        sum += number;
                    }
                }

                Console.WriteLine("Sum of entered numbers: " + sum);
        }
    }
}
    

