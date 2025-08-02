using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class NonGenericCollections
    {
        //Assignment 1: List 



        static void Main()
        {
            // Assignment 1: ArrayList
            Console.WriteLine("=== ArrayList Demo ===");
            ArrayList arrayList = new ArrayList();

            // Add 10 elements
            arrayList.Add("Rohini");
            arrayList.Add("Janavi");
            arrayList.Add("Dimpal");
            arrayList.Add("Rahul");
            arrayList.Add(50);
            arrayList.Add("kian");
            arrayList.Add("shrinu");
            arrayList.Add("Pruthvi");
            arrayList.Add("Bhuvi");
            arrayList.Add(80);

            Console.WriteLine("ArrayList after adding 10 elements:");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }

            // Remove element by value
            arrayList.Remove(50);
            arrayList.Remove(80);

            // Remove element by index
            //arrayList.RemoveAt(5);



            Console.WriteLine("\nArrayList after removing elements:");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }




            //Assignment : 2 
            //Hashtable

            Console.WriteLine("\n\n=== Hashtable Demo ===");

            Hashtable myHashtable = new Hashtable();

            // Add 5 key-value pairs
            myHashtable.Add("id", 101);
            myHashtable.Add("name", "Rohini");
            myHashtable.Add("city", "Burhanpur");
            myHashtable.Add("email", "Rohini@example.com");
            myHashtable.Add("address", "Madhya Pradesh");

            Console.WriteLine("Hashtable after adding 5 key-value pairs:");
            foreach (DictionaryEntry entry in myHashtable)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value}");
            }

            // Modify value
            myHashtable["city"] = "Pune";

            // Delete element by key
            myHashtable.Remove("address");

            Console.WriteLine("\nHashtable after modifying and deleting an element:");
            foreach (DictionaryEntry entry in myHashtable)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value}");

            }












        }
    }
}