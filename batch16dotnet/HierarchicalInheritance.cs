using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{

    class Shape
    {
        public string Color;

        public void DisplayDetails()
        {
            Console.WriteLine("Color of shape: " + Color);
        }
    }

    class Circle : Shape
    {
        public void Show()
        {
            Console.WriteLine("This is a Circle.");
        }
    }

    class Rectangle : Shape
    {
        public void Show()
        {
            Console.WriteLine("This is a Rectangle.");
        }
    }

    internal class HierarchicalInheritance
    {
        static void Main()
        {
            Circle c = new Circle();
            c.Color = "Red";
            c.DisplayDetails();
            c.Show();

            Console.WriteLine();

            Rectangle r = new Rectangle();
            r.Color = "Blue";
            r.DisplayDetails();
            r.Show();
        }


    }
}
