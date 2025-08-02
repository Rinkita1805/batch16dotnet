using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class GenericCollections
    {
        //LIST...................
        static void Main(string[] args)
        {
            List<string> myList = new List<string>() { "Rose", "Lily", "Tulip", "Daisy", "Marigold" };

            Console.WriteLine("\nOriginal List:");

            foreach (var item in myList)
            {
                Console.WriteLine(item);
            }

            // Adding Elements 

            myList.Add("Jasmine");

            Console.WriteLine("\nAfter adding 'Jasmine':");

            foreach (var item in myList)
            {
                Console.WriteLine(item);
            }

            // Removing Elements 
            myList.Remove("Lily");
            Console.WriteLine("\nAfter removing 'Lily':");
            foreach (var item in myList)
            {
                Console.WriteLine(item);
            }

            // Inserting Elements 
            myList.Insert(2, "Sunflower");
            Console.WriteLine("\nAfter inserting 'Sunflower' at index 2:");
            foreach (var item in myList)
            {
                Console.WriteLine(item);
            }

            // Clear
            myList.Clear();
            Console.WriteLine("\nAfter clearing the list:");
            Console.WriteLine("List count: " + myList.Count);

            /////////////////////////////////////////////////////////////////////////////////////////////////////////

            // Assignment 1: HashSet

            HashSet<string> hashSet1 = new HashSet<string>() { "Apple", "Banana", "Cherry", "Date", "berry" };
            Console.WriteLine("Original HashSet:");
            foreach (var item in hashSet1)
            {
                Console.WriteLine(item);
            }

            // Insert (Add) 

            hashSet1.Add("Mango");
            Console.WriteLine("\nAfter adding 'Mango':");
            foreach (var item in hashSet1)
            {
                Console.WriteLine(item);
            }

            // Remove

            hashSet1.Remove("Banana");
            Console.WriteLine("\nAfter removing 'Banana':");
            foreach (var item in hashSet1)
            {
                Console.WriteLine(item);
            }

            // UnionWith

            HashSet<string> hashSet2 = new HashSet<string>() { "Grapes", "Apple", "Honeydew" };
            hashSet1.UnionWith(hashSet2);
            Console.WriteLine("\nAfter UnionWith:");
            foreach (var item in hashSet1)
            {
                Console.WriteLine(item);
            }

            // IntersectionWith

            hashSet1.IntersectWith(new HashSet<string> { "Apple", "Date", "Kiwi" });
            Console.WriteLine("\nAfter IntersectionWith:");
            foreach (var item in hashSet1)
            {
                Console.WriteLine(item);
            }











        }

    }

}
    
