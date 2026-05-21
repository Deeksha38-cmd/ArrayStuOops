using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayStuOops
{
    class Student
    {
        int sid;
        string sname;
        public Student(int sid, string sname)
        {
            this.sid = sid;
            this.sname = sname;
        }
        public void display()
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is " + sname);
            Console.WriteLine("_________________________");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enetr number of students");
            int n = int.Parse(Console.ReadLine());
            Student[] students = new Student[n];
            for(int i=0;i<n;i++)
            {
                Console.WriteLine("\n Enter Student Details");
                Console.WriteLine("Enter Student id ");
                int id = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Student Name");
                string name = Console.ReadLine();
                students[i] = new Student(id, name);
            }
            Console.WriteLine("Student Details are");
            for(int i=0;i<students.Length;i++)
            {
                students[i].display();

            }
        }
    }
}
