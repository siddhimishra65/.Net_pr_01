using System;

namespace StudentAdmissionManagement
{
    // Class
    class Student
    {
        // Private data members - Access Modifier
        private int studentId;
        private string studentName;
        private string course;
        private int age;

        // Constructor
        public Student(int id, string name, string courseName, int studentAge)
        {
            studentId = id;
            studentName = name;
            course = courseName;
            age = studentAge;
        }

        // Public method to display student details
        public void DisplayStudentDetails()
        {
            Console.WriteLine("\n--- Student Admission Details ---");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Course       : " + course);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Object creation
            Student student1 = new Student(
                101,
                "Siddhi Mishra",
                "B.Tech Computer Engineering",
                20
            );

            // Calling public method
            student1.DisplayStudentDetails();

            Console.ReadLine();
        }
    }
}