using System;

namespace StudentExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create first student object
            Student student1 = new Student("Alice", 16, "10th");

            // Create second student object
            Student student2 = new Student("Bob", 17, "11th");

            // Display instance field values
            Console.WriteLine("Student 1 Details:");
            Console.WriteLine($"Name: {student1.name}, Age: {student1.age}, Grade: {student1.grade}");

            Console.WriteLine("\nStudent 2 Details:");
            Console.WriteLine($"Name: {student2.name}, Age: {student2.age}, Grade: {student2.grade}");

            // Display static field value
            Console.WriteLine($"\nSchool Name (Static Field): {Student.schoolName}");
        }
    }
}
