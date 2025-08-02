using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    class Person
    {
        protected int employeeID;
        protected string employeeName;
        protected string address;

        protected void DisplayEmployeeDetails()
        {
            Console.WriteLine($"Employee ID is :{employeeID}");
            Console.WriteLine($"Employee Name is :{employeeName}");
            Console.WriteLine($"Employee address is :{address}");
        }
    }
    class Employee : Person
    { 
        public Employee()
        {
            //Employee details 
            employeeID = 5;
            employeeName = "RINKITA";
            address = "Madhya pradesh";
        }
        public void Details()
        { 
            DisplayEmployeeDetails();
        }
    }
    class Protected
    {
        static void Main()
        {
            Employee emp = new Employee();
            emp.Details();
        }

    }












}
   