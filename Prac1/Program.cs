using System;

namespace AdmissionManagement
{
    class Student
    {
        private static int NextId = 1001;

        public int StudentId;
        public string Name;
        public double Percentage;
        public string Course;

        private string AdmissionStatus;

        public Student(string name, double percentage, string course)
        {
            StudentId = NextId++;
            Name = name;
            Percentage = percentage;
            Course = course;
            AdmissionStatus = "Not Processed";
        }

        public void CheckEligibility()
        {
            if (Percentage >= 60)
                AdmissionStatus = "Admission Confirmed";
            else
                AdmissionStatus = "Admission Rejected";
        }

        public void Display()
        {
            Console.WriteLine("\n----------- STUDENT REPORT -----------");
            Console.WriteLine("Student ID       : " + StudentId);
            Console.WriteLine("Student Name     : " + Name);
            Console.WriteLine("Percentage       : " + Percentage + "%");
            Console.WriteLine("Selected Course  : " + Course);
            Console.WriteLine("Admission Status : " + AdmissionStatus);
            Console.WriteLine("--------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Student Admission Management System");
         

            Student s = new Student("DWIJ DAVE", 82.5, "Computer Engineering");

            s.CheckEligibility();

            s.Display();

            Console.ReadKey();
        }
    }
}