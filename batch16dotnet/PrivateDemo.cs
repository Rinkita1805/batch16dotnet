using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class PrivateDemo
    {
        private void ShowSecret()
        {
            Console.WriteLine("This is a secret method");
        }
      
      public void AccessPrivateMethod()
      {
       ShowSecret();
      }

        static void Main(string[] args)
        {
            PrivateDemo demo = new PrivateDemo();
            demo.ShowSecret();
        }
    }
}