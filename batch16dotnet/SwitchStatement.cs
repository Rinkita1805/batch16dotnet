using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class SwitchStatement
    {
        static void Main(string[] args)
        {
            // Switch Statement - Food Menu

            Console.WriteLine("Welcome to the High Rise Restourant , Burhanpur");
            Console.WriteLine("......Food Menu...");
            Console.WriteLine("Please choose an item:");
            Console.WriteLine("1. Burger - 200");
            Console.WriteLine("2. Pizza -700");
            Console.WriteLine("3. Salad -150");
            Console.Write("Enter the number of your choice (1-3): ");

            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You selected Burger. Price:200");
                    break;
                case 2:
                    Console.WriteLine("You selected Pizza. Price:700");
                    break;
                case 3:
                    Console.WriteLine("You selected Salad. Price:150");
                    break;
                default:
                    Console.WriteLine("Please choose between 1 to 3.");
                    break;

            }
        }

    }
}