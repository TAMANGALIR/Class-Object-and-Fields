using System;

namespace StudentExample
{
    // Define the Student class
    public class Student
    {
        // Instance fields
        public string name;
        public int age;
        public string grade;

        // Static field
        public static string schoolName = "ABC School";

        // Constructor (optional)
        public Student(string name, int age, string grade)
        {
            this.name = name;
            this.age = age;
            this.grade = grade;
        }
    }
}
