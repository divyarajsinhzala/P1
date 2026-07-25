using System;

namespace StudentAdmissionManagement
{
    class Student
    {
        private int studId;
        private string studName;
        private int age;
        private string course;
        private double tuitionFee;

        public Student(int id, string name, int age, string course, double fee)
        {
            studId = id;
            studName = name;
            this.age = age;
            this.course = course;
            tuitionFee = fee;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("\nStudent Admission Details");
            Console.WriteLine("Student ID : " + studId);
            Console.WriteLine("Student Name : " + studName);
            Console.WriteLine("Age : " + age);
            Console.WriteLine("Course : " + course);
            Console.WriteLine("Admission Fee : " + tuitionFee);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Select Course:");
            Console.WriteLine("1. B.Tech");
            Console.WriteLine("2. BCA");
            Console.WriteLine("3. BBA");
            Console.Write("Enter choice (1-3): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            string course = "B.Tech";
            double fee = 85000;

            if (choice == 2)
            {
                course = "BCA";
                fee = 45000;
            }
            else if (choice == 3)
            {
                course = "BBA";
                fee = 50000;
            }

            Student student1 = new Student(id, name, age, course, fee);
            student1.DisplayDetails();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}