using System;

namespace StudentAdmission
{
    class Student
    {
        // Public Data Members
        public int Id;
        public string Name;
        public string Course;

        // Private Data Member
        private double Fees;

        // Constructor
        public Student()
        {
            Console.WriteLine("Student Admission Management");
        }

        // Method to Accept Details
        public void GetData()
        {
            Console.Write("Enter Student ID: ");
            Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Course: ");
            Course = Console.ReadLine();

            Console.Write("Enter Fees: ");
            Fees = Convert.ToDouble(Console.ReadLine());
        }

        // Scholarship Method
        public void Scholarship()
        {
            if (Fees >= 50000)
            {
                Fees = Fees - (Fees * 0.10);   // 10% Scholarship
                Console.WriteLine("Scholarship Applied (10%)");
            }
            else
            {
                Console.WriteLine("No Scholarship");
            }
        }

        // Method to Display Details
        public void ShowData()
        {
            Console.WriteLine("\nStudent Details");
            Console.WriteLine("Student ID : " + Id);
            Console.WriteLine("Name       : " + Name);
            Console.WriteLine("Course     : " + Course);
            Console.WriteLine("Final Fees : " + Fees);
        }

        static void Main(string[] args)
        {
            Student s = new Student();   // Object

            s.GetData();
            s.Scholarship();
            s.ShowData();
            Console.ReadKey();
        }
    }
}