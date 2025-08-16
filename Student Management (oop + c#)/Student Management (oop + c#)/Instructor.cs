using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management__oop___c__
{
    internal class Instructor:Person
    {
        public Instructor(int id, string name, string specialization, int age) : base(id, name, age)
        {
            this.Specialization = specialization;
        }
        public string Specialization { get; set; }
        //print details for instructor 
        public string printdetails()
        {
            string detail = $"id ={Id}\n name {Name}\n age = {Age}\n specialization = {Specialization}";
            Console.WriteLine(detail);
            return detail;
        }
    }
}
//class instructor doneeeeeeeeeeeeeeeeeee!!