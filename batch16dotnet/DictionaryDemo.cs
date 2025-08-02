using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal class DictionaryDemo
    {
        static void Main()
        {
            // Create a dictionary with 10 students
            Dictionary<int, string> students = new Dictionary<int, string>()
          {
            { 1, "Amit" },
            { 2, "Rita" },
            { 3, "Sohan" },
            { 4, "Neha" },
            { 5, "Kunal" },
            { 6, "Pooja" },
            { 7, "Rahul" },
            { 8, "Sneha" },
            { 9, "Deepak" },
            { 10, "Anita" }
          };

            // Display all students
            Console.WriteLine("All Students:");

            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            }

            // Modify student with ID 2
            students[2] = "Reena";

            // Remove student with ID 3
            students.Remove(3);

            // Display updated students
            Console.WriteLine("Updated Student List:");

            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            }

            // Check for a specific student
            Console.WriteLine(" if ID 5 exists:");

            if (students.ContainsKey(5))
            {
                Console.WriteLine("ID 5 is present: " + students[5]);
            }
            else
            {
                Console.WriteLine("ID 5 not found.");
            }

            // Clear the dictionary
            students.Clear();
            Console.WriteLine("All students removed. Total count: " + students.Count);
        }
    }
}