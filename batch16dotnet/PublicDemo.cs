using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class PublicDemo
    {
        public void ShowMessage()
        {
            Console.WriteLine("Hello From PublicDemo");
        }
    }   
        class Program
        {
            static void Main(string[] args)
            {
                PublicDemo demo = new PublicDemo();
                demo.ShowMessage();

            }

        }
    
}
