using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{

    //base class or parent class
    class Person2
    {
        public string Name;
        public int Age;
        public int Id;
        public Person2()
        {
            Name = "";
            Age = 0;
        }

        public void DisplayPerson()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
        }
    }
    //derived class or child class 
    class Student : Person2
    {
        public void DisplayStudent()
        {
            Console.WriteLine("Id:" + Id);
            Console.WriteLine("Student record shown..");
        }
    }
    //MAinn Method
    internal class SingleInheritance
    {
        static void Main()
        {
            Student s1 = new Student();
            s1.Name = "Rinkita";
            s1.Age = 23;
            s1.Id = 2;
            s1.DisplayPerson();
            s1.DisplayStudent();
        }
    }
}
