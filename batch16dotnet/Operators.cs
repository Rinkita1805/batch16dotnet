using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class Operators
    {
        static void Main()
        {
            //ARITHMETIC OPERATORS

            int x = 24;
            int y = 12;

           
            Console.WriteLine($"Where X is : {x} and Y is : {y}\n");
            Console.WriteLine(".......ARITHMETIC OPERATORS.......");
            Console.WriteLine($"Addition of Two Number is: {x + y}");
            Console.WriteLine($"Substraction of Two Number is: { x - y}");
            Console.WriteLine($"Multiplication of Two Number is :{x * y}");
            Console.WriteLine($"Division of Two Number is : {x / y}");
            Console.WriteLine($"Mod of Two Number is: {x % y}");

            //RELATIONAL OPERATORS
            Console.WriteLine("......RELATIONAL OPERATORS.......");
            Console.WriteLine($"x==y is:{x == y}");
            Console.WriteLine($"x!=y is :{x != y}");
            Console.WriteLine($"x>y is : {x > y}");
            Console.WriteLine($"x<y is : {x < y}");
            Console.WriteLine($"x>=y is : {x >= y}");
            Console.WriteLine($"x<=y is :{x <= y}");

            //LOGICAL OPERATORS

            bool X = true;
            bool Y = false ;


            Console.WriteLine("......LOGICAL OPERATORS.......");
            Console.WriteLine($"X && Y is : {X && Y}");
            Console.WriteLine($"X || Y is : {X || Y}");
            Console.WriteLine($"!X is {!X}");
            Console.WriteLine($"!Y is {!Y}");





        }
    }
}
