using System;

namespace StudentRecord
{
    class Student
    {
        private int id;
        private string name;
        private double gpa;



        public double Gpa
        {
            get { return gpa; }
            set
            {
                if (value < 0.0 || value > 4.0)
                {
                    throw new ArgumentOutOfRangeException("GPA must be between 0.0 and 4.0");
                }
                gpa = value;
            }
        }


        
        public void DisplayRecord(int id , string n, double g)
        {
            id = id;
            name = n;
            Gpa = g;
            Console.WriteLine("Student ID: " + id);
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Student GPA: " + Gpa);


        }
    }

    public class program
    {
        public static void Main(string[] args)
        {
            Student studentOne = new Student();
            Student studentTwo = new Student();
            studentOne.DisplayRecord(1, "ahmed" , 3.2);
            studentTwo.DisplayRecord(2, "khaled" , 4.0);
        }
    }

}