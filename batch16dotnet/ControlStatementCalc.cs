using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class ControlStatementCalc
    {
        static void Main()
        {
            Console.Write("ENTER A NUMERICAL GRADE (0 - 100): ");
            int score = Convert.ToInt32(Console.ReadLine());

            if (score >= 90 && score <= 100)
            {
                Console.WriteLine("MY GRADE IS: A");
                Console.WriteLine("EXCELLANT");
            }
            else if (score >= 80)
            {
                Console.WriteLine("MY GRADE IS:B");
                Console.WriteLine("VERY GOOD");
            }
            else if (score >= 60)
            {
                Console.WriteLine(" MY GRADE IS: C");
                Console.WriteLine("GOOD");

            }
            else if (score >= 40)
            {
                Console.WriteLine("MY GRADE IS : D");
                Console.WriteLine("BAD");
            }
            else if (score >= 20)
            {
                Console.WriteLine("MY GRADE IS: E");
                Console.WriteLine("VERY BAD");
            }
            else
            {
                Console.WriteLine("MY GRADE IS: F");
                Console.WriteLine("FAIL");
            }
        }
    }
}


