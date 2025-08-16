using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
  
namespace Student_Management__oop___c__
{
    internal class School
    {
        List<Student> students = new List<Student>();
        List<Course> courses = new List<Course>();
        List<Instructor> instructors = new List<Instructor>();
        public void Clear(int nummm)
        {
            switch (nummm)
            {
                case 1:
                    if(students.Count != 0)
                    {
                        students.Clear();
                        Console.WriteLine("Students List Is Cleared");
                        break;
                    }
                    Console.WriteLine("sorry your list is empty");
                    break;
                case 2:
                    if(courses.Count != 0)
                    {
                        courses.Clear();
                        Console.WriteLine("Courses List Is Cleared");
                        break;
                    }
                    Console.WriteLine("sorry your list is empty");
                    break;
                case 3:
                    if(instructors.Count != 0)
                    {
                        instructors.Clear();
                        Console.WriteLine("Instructors List Is Cleared");
                        break;
                    }
                    Console.WriteLine("sorry list is empty");
                    break;
                default:
                    Console.WriteLine("#Ooops!!!!!! >> Input Out Of Scope");
                break;
            }
        }
        //check instructorid already exists or not 
        public bool Check_instructorid_exists(int intttid)
        {
            for(int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].Id == intttid)
                {
                    return false;
                }
            }
            return true;
        }
        //check courseid already exists or not 
        public bool Check_courseid_exists(int corrid)
        {
            for(int i = 0;i< courses.Count;i++)
            {
                if (courses[i].Courseid== corrid)
                {
                    return false;
                }
            }
            return true;
        }
        //check studentid already exists or not
        public bool Check_studentid_exists(int studid)
        {
            for(int i=0; i<students.Count; i++)
            {
                if (students[i].Id == studid)
                {
                    return false;
                }
            }
            return true;
        }
        //Add student into student list
        public bool Add_Student(Student stu)
        {
            if (stu == null)
                return false;
            students.Add(new Student(stu.Id, stu.Name, stu.Age));
            return true;
        }
        //Add course into course list 
        public bool Add_course(Course course)
        {
            if (course == null) return false;
            courses.Add(new Course(course.Courseid, course.Title, course.Instructor));
            return true;
        }
        //Add Instructor into instructor list  
        public bool Add_Instructor(Instructor instt)
        {
            if (instt == null) return false;
            instructors.Add(new Instructor(instt.Id, instt.Name, instt.Specialization, instt.Age));
            return true;
        }
        //Display all instructor data
        public void Show_all_instructor()
        {
            if (instructors.Count != 0)
            {
                Console.WriteLine("--------------------All Instructors In The School-------------------");
                for (int i = 0; i < instructors.Count; i++)
                {
                    Console.WriteLine($"Instructor-Id = {instructors[i].Id}");
                    Console.WriteLine($"Instructor-name = {instructors[i].Name}");
                    Console.WriteLine($"Instructor-specializtion = {instructors[i].Specialization}");
                    Console.WriteLine($"Instructor-Age = {instructors[i].Age}");
                    Console.WriteLine("-------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Sorry, I can't display the list of Instructors because your instructor list is empty");
            }
        }
        // Display all courses data
        public void Show_all_courses()
        {
            if (courses.Count != 0)
            {
                Console.WriteLine("--------------------All courses In The School-------------------");
                for (int i = 0; i < courses.Count; i++)
                {
                    Console.WriteLine($"Course-Id = {courses[i].Courseid}");
                    Console.WriteLine($"Title = {courses[i].Title}");
                    Console.WriteLine($"Instructor = {courses[i].Instructor.Name}");
                    Console.WriteLine("-------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Sorry, I can't display the list of courses because your courses list is empty");
            }
        }
        //Search for the student using only ID
        public Student Find_student_id(int studentid)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].Id == studentid)
                {
                    Console.WriteLine($"-------------Yes I Found StudentId number >> {studentid}-----------------");
                    for (int j = 0; j < 1; j++)
                    {
                        Console.WriteLine($"Student-Id = {students[i].Id}");
                        Console.WriteLine($"Student-Name = {students[i].Name}");
                        Console.WriteLine($"Student-Age = {students[i].Age}");
                        //return the number of courses in which he is registered
                        Console.WriteLine($"numberisenroll = {students[i].Courses.Count}\n");
                        Console.WriteLine("-------------------------------");
                    }
                    return students[i];
                }
            }
            Console.WriteLine($"Not found student-Id number {studentid}");
            return null;
        }
        //Search for the course using only ID
        public Course Find_course_id(int courseid)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Courseid == courseid)
                {
                    Console.WriteLine($"-------------Yes I Found course Id number >> {courseid}-----------------");
                    Console.WriteLine($"courseid = {courses[i].Courseid}\n" +
                        $"title = {courses[i].Title}\n instructor = {courses[i].Instructor.Name}");
                    Console.WriteLine("------------------------");
                    return courses[i];
                }
            }
            Console.WriteLine($"Not Found Course-Id Number {courseid}");
            return null;
        }
        //search for instructor using only name
        public Instructor Find_instructor_name(string name)
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].Name == name.ToLower())
                {
                    return instructors[i];
                }
            }
            Console.WriteLine(">>>>>>>>>>>>>>");
            Console.WriteLine("not found this instructor");
            Console.WriteLine(">>>>>>>>>>>>>>");
            return null;
        }
        //Search for the Instructor using only ID
        public Instructor Find_instructor_id(int instructorid)
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].Id == instructorid)
                {
                    Console.WriteLine($"-------------Yes I Found Instructor Id number >> {instructorid}-----------------");
                    Console.WriteLine($"instructorid = {instructors[i].Id}\n" +
                        $"instructorname = {instructors[i].Name}\n instructorspecializtion = {instructors[i].Specialization}\n " +
                        $"instructorage = {instructors[i].Age}");
                    Console.WriteLine("--------------------------");
                    return null;
                }

            }
            Console.WriteLine($"Not Found Instructor-Id number {instructorid}");
            return null;
        }
        //Student registration in a specific course
        public bool Enroll(int studentid, int corid)
        {
            //find the student
            Student student = Find_student_id(studentid);
            if (student == null)
            {
                Console.WriteLine($"Sorry not found  studentid number  {studentid} and not added");
                return false;
            }
            //find the coure
            Course course =Find_course_id(corid);
            if (course == null)
            {
                Console.WriteLine($"Sorry not found course  {corid} and not added");
                return false;
            }
            if (student.Courses.Contains(course))
            {
                Console.WriteLine($"Ooops!! >> This student {student.Name} already Enrolled");
                return false;
            }
            //adddtudent in the course
            student.Courses.Add(course);
            Console.WriteLine($"The course ID > {corid} has been registered for the student {studentid}.");
            return true;
            Console.WriteLine(">>>>>>>>>>>>>>>");
        }
        //Display all student data
        public void Show_all_student()
        {
            if (students.Count != 0)
            {
                Console.WriteLine("--------------------All Students In The School-------------------");
                for (int i = 0; i < students.Count; i++)
                {
                    Console.WriteLine($"Student-Id = {students[i].Id}");
                    Console.WriteLine($"Student-Name = {students[i].Name}");
                    Console.WriteLine($"Student-Age = {students[i].Age}");
                    //return the number of courses in which he is registered
                    Console.WriteLine($"numberisenroll = {students[i].Courses.Count}\n");
                    Console.WriteLine("-------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Sorry, I can't display the list of students because your students list is empty");
            }
        }
        //extra methods

        // Check_thestudent_enrolled_in_specific_course
        public bool Check_thestudent_enrolled_in_specific_course(int stuid, int courid)
        {
            Student stuu = Find_student_id(stuid);
            if (stuu == null) return false;

            Course cc = Find_course_id(courid);
            if (cc == null) return false;

            if (stuu.Courses.Contains(cc))
            {
                Console.WriteLine($"Yes this student {stuu.Name} is Enrolled ");
                return true;
            }
            Console.WriteLine($"This student {stuu.Name} is not Enrolled");
            return false;

        }
        //return instructorname + course name
        public void instruvtorsname_bycoursename()
        {
            if (courses.Count != 0)
            {
                Console.WriteLine("----------------------------");
                for (int i = 0; i < courses.Count; i++)
                {
                    Console.WriteLine($"Course_Name >>> {courses[i].Title}\n");
                    Console.WriteLine($"Instructor_Name >>>> {courses[i].Instructor.Name}");
                    Console.WriteLine("---------");
                }
            }
            else
            {
                Console.WriteLine("Sorry your list is empty ");
            }
        }

    }
}

// class school doneeeeeeeeeee!!!!!!!!!