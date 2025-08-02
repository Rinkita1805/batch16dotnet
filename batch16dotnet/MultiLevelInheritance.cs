using batch16dotnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{

    class Persons
    {
        public string Name;
        public int Age;
    }

    class Teacher : Persons
    {
        public string Subject;
        public string School;

        public void ShowTeacher()
        {
            Console.WriteLine("Name:" + Name);
            Console.WriteLine("Age:" + Age);
            Console.WriteLine("Subject:" + Subject);
            Console.WriteLine("School:" + School);
        }
    }

    class Principal : Teacher
    {
        public void ShowPrincipal()
        {
            Console.WriteLine("Yes!I am the Principal Of this school");
        }
    }


    internal class MultiLevelInheritance
    {
        static void Main()
        {
            Principal p = new Principal();
            p.Name = "Mr.Pawar";
            p.Age = 50;
            p.Subject = "Math";
            p.School = "Exellence Academy";
            p.ShowTeacher();
            p.ShowPrincipal();
        }
    }



}
    

