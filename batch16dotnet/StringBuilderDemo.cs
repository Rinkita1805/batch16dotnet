using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace batch16dotnet
{
    internal class StringBuilderDemo
    {
        static void Main()
        {
            //string 

            string str = "Hello world ";
            Console.WriteLine(str);

            str = "Text";
            Console.WriteLine(str);

            string Firstname = "Rinkita";
            string Lastname = "Kokatnoor";
            string Fullname = Firstname + Lastname ;
            Console.WriteLine(Fullname);


            //String Builder 

            //creating object for string builder

            System.Text.StringBuilder Sb = new System.Text.StringBuilder();

            Sb.Append("My Name");
            Sb.Append(" is ");
            Sb.Append("Rinkita ");
            Sb.Append("Kokatnoor ");

            Console.WriteLine(Sb);

            //To Add the value in specific Index

            Sb.Insert(11, "Mrs.");

            //To Replace 
            Sb.Replace("Kokatnoor", "Allapurkar");
            Console.WriteLine(Sb);
            Sb.Clear();
   
        
        }

    }
}
