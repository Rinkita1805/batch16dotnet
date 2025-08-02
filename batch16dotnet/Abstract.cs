using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{

  

    abstract class Shape1
    {
        // Abstract method - must be implemented in derived classes
        public abstract double CalculateArea();

        // Non-abstract method - can be overridden
        public virtual void Display()
        {
            Console.WriteLine("This is a shape.");
        }
    }

    class rectangle : Shape1
    {
        double length;
        double width;

        public rectangle(double l, double w)
        {
            length = l;
            width = w;
        }

        public override double CalculateArea()
        {
            return length * width;
        }

        public override void Display()
        {
            Console.WriteLine("This is a Rectangle.");
            Console.WriteLine("Length: " + length);
            Console.WriteLine("Width: " + width);
            Console.WriteLine("Area: " + CalculateArea());
        }
    }

    class circle : Shape1
    {
        double radius;

        public circle(double r)
        {
            radius = r;
        }

        public override double CalculateArea()
        {
            return Math.PI * radius * radius;
        }

        public override void Display()
        {
            Console.WriteLine("This is a Circle.");
            Console.WriteLine("Radius: " + radius);
            Console.WriteLine("Area: " + CalculateArea().ToString("F2"));
        }
    }

    internal class Abstract
    {
        static void Main(string[] args)
        {
            // Create a Rectangle
            Shape1 rect = new rectangle(10, 5);
            rect.Display();

            Console.WriteLine();

            // Create a Circle
            Shape1 circ = new circle(7);
            circ.Display();

            Console.ReadLine(); 
        }
    }


}

