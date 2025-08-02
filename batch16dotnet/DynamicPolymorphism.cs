using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{

    class Vehicle
    {
        public virtual void StartEngine()
        {
            Console.WriteLine("Vehicle engine started.");
        }
    }

    // Derived class: Car
    class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started.");
        }
    }

    // Derived class: Truck
    class Truck : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Truck engine started.");
        }
    }

    // Main Program
    class Program1
    {
        static void Main()
        {
            // Base class reference to Car object
            Vehicle myCar = new Car();
            myCar.StartEngine();  // Calls Car's version

            // Base class reference to Truck object
            Vehicle myTruck = new Truck();
            myTruck.StartEngine();  // Calls Truck's version
        }
    }

}
