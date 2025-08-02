using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    class Enum
    {
        //Defining enum 

        enum Year
        {
            January,
            February,
            March,
            April,
            June,
            July,
            August,
            September,
            Octomnber,
            November,
            December
        }

        static void Main()
        {
            Year month1 = Year.January;
            Year month2 = Year.December;

            DisplayMonthStatus(month1);
            DisplayMonthStatus(month2);

        }
        static void DisplayMonthStatus(Year month)
        {
            if (month == Year.January)
            {
                Console.WriteLine($"{month} is the 1st month of the Year");
            }
            else if (month == Year.December)
            {
                Console.WriteLine($"{month} is the Last month of the Year ");
            }
            else
            {
                Console.WriteLine($"{month} is the Middle month of the Year");
            }
            
           
        }
    }



}
