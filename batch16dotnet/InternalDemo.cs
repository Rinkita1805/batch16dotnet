using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class InternalDemo
    {
        internal void ShowInternalMessage()
        {
            Console.WriteLine("This Is a Internal Method!");
        }

        static void Main()
        {
          InternalDemo obj = new InternalDemo();
            obj.ShowInternalMessage();

        }
    }
}
