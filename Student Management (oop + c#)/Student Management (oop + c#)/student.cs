using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management__oop___c__
{
    internal class Student:Person
    {
        public Student(int id, string name, int age) : base(id, name, age) { }
 
        public List<Course> Courses { get;  set; }= new List<Course>();
        //enrool student into course
        public bool Enroll(Course course)
        {
            if (course == null) return false;

                Courses.Add(course);
                return true;
        }
        //print data for class student
        public string printDetails()
        {
            string detail = $"id ={Id}\n name {Name}\n age = {Age}\n numberofcourses = {Courses.Count}";
            Console.WriteLine(detail);
            Console.WriteLine("----------------------- course info :");
            for(int i = 0;i<Courses.Count;i++)
            {
                Console.WriteLine(Courses[i].Courseid);
                Console.WriteLine(Courses[i].Title);
                Console.WriteLine(Courses[i].Instructor.Name);
                Console.WriteLine(Courses[i].Instructor.Specialization);
            }
            return detail;
        }

    }
}
// class student doneeeeeeeeeeeeeeeeee!!
