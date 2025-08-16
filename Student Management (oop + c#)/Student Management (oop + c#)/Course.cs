using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management__oop___c__
{
    internal class Course
    {
        public Course(int Courseid, string title,Instructor instructor)
        {
            this.Courseid = Courseid;
            this.Title = title;
            this.Instructor = instructor;
        }

        public int Courseid { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }
        //print datails for courses
        public string printdetails()
        {
            string details=($"courseid = {Courseid} \n title = {Title}\n instructor = {Instructor.Name}");
            Console.WriteLine(details);
            return details;

        }

    }
}
//class courses doneeeeeeeeeeeeeee!!!!!
