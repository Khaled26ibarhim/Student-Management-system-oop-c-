using System.Transactions;

namespace Student_Management__oop___c__
{
    internal class Program
    { 
        static void Main(string[] args)
        {
            //object from class school
            School school = new School();
            Reapeat();
            while (true)
            {
                Console.WriteLine("Enter your choice from this list");
                string number1 = Console.ReadLine();
                if (Check_vaild_integer(number1) == 0) break;
                switch (Check_vaild_integer(number1))
                {
                    //Fetch Add instructor method
                    case 1:
                        //get id from user with handle all error
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        Console.Write("Instructor-Id =");
                        string innstructor_id = Console.ReadLine();
                        int res_instructorid = Check_vaild_integer(innstructor_id);
                        if (res_instructorid == 0) break;
                        else if (school.Check_instructorid_exists(res_instructorid) != true)
                        {
                            Console.WriteLine("sorry this instructor already exists");
                            break;
                        }
                        //get age from user with handle all error
                        Console.Write("Instructor-Age =");
                        string instructorage = Console.ReadLine();
                        int res_instructorage = Check_vaild_integer(instructorage);
                        if (res_instructorage == 0) break;
                        if (res_instructorage > 99 || res_instructorage < 23)
                        {
                            Console.WriteLine("your age is not vaild may be age start from 23 to 99 ");
                            break;
                        }
                        //get name from user with handle all error
                        Console.Write("Instructor-Name =");
                        string instructorname = Console.ReadLine().ToLower();
                        if (Check_vaild_string(instructorname) == "") break;
                        //get instructor specialization from user with handle all error
                        Console.Write("Instructor-Specialization =");
                        string specialization = Console.ReadLine();
                        if (Check_vaild_string(specialization) == "") break;
                        //object from class instructor and push parameters and add instructor to instructors list
                        Instructor inst = new Instructor(res_instructorid, instructorname, specialization, res_instructorage);
                        school.Add_Instructor(inst);
                        Console.WriteLine($"-------------------Done Instructor {instructorname} Is Added--------------");
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        break;
                    //Fetch Add student method 
                    case 2:
                        //get id from user with handle all error
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        Console.Write("Student-Id =");
                        string id = Console.ReadLine();
                        int res_id = Check_vaild_integer(id);
                        if (res_id == 0) break;
                        else if (school.Check_studentid_exists(res_id) != true)
                        {
                            Console.WriteLine("sorry this student already exsist");
                            break;
                        }
                        //get age from user with handle all error
                        Console.Write("Student-Age =");
                        string age = Console.ReadLine();
                        int res_age = Check_vaild_integer(age);
                        if(res_age== 0) break; 
                        else if (res_age > 99 || res_age < 1)
                        {
                            Console.WriteLine("your age is not vaild may be start from 1 to 99 ");
                            break;
                        }
                        //get name from user with handle all error
                        Console.Write("Student-Name =" );
                        string name = Console.ReadLine();
                        if (Check_vaild_string(name) =="") break;
                        Student stu = new Student(res_id,name,res_age);
                        school.Add_Student(stu);
                        Console.WriteLine($"-------------------Done Student {name} Is Added--------------");
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        break;
                    //Fetch Add course method
                    case 3:
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        //get id from user with handle all error
                        Console.Write("Course-Id =");
                        string course_id = Console.ReadLine();
                        int res_courseid = Check_vaild_integer(course_id);
                        if( res_courseid == 0) break;
                        else if(school.Check_courseid_exists(res_courseid)!= true)
                        {
                            Console.WriteLine("sorry this course already exsist");
                            break;
                        }
                        //get age from user with handle all error
                        Console.Write("Title =");
                        string Title = Console.ReadLine();
                        if (Check_vaild_string(Title) == "") break;
                        //get name from user with handle all error
                        Console.Write("instrctor-name =");
                        string inst_name = Console.ReadLine();
                        if (Check_vaild_string(inst_name) == "") break;
                        if (school.Find_instructor_name(inst_name) == null) break;
                        Course co=new Course(res_courseid,Title, school.Find_instructor_name(inst_name));
                        school.Add_course(co);
                        Console.WriteLine($"-------------------Done course {Title} Is Added--------------");
                        Console.WriteLine(">>>>>>>>>>>>>>");
                        break;
                    //Print All students list
                    case 4:
                        school.Show_all_student();
                    break ;
                    //Print All courses list
                    case 5:
                        school.Show_all_courses();
                    break ;
                    //Print All instructors list
                    case 6:
                        school.Show_all_instructor();
                    break ;
                    //Search for the student's by id
                    case 7:
                        Console.WriteLine("Enter the student id  ");
                        string student_id_search = Console.ReadLine();
                        if (Check_vaild_integer(student_id_search) == 0) break;
                        school.Find_student_id(Check_vaild_integer(student_id_search));
                    break;
                    //search for the course by id
                    case 8:
                        Console.WriteLine("Enter the course id  ");
                        string course_id_search = Console.ReadLine();
                        if (Check_vaild_integer(course_id_search) == 0) break;
                        school.Find_course_id(Check_vaild_integer(course_id_search));
                    break;
                    //search for the instructor by id
                    case 9:
                        Console.WriteLine("Enter the insturctor id  ");
                        string Instructor_id_search = Console.ReadLine();
                        if (Check_vaild_integer(Instructor_id_search) == 0) break;
                        school.Find_instructor_id(Check_vaild_integer(Instructor_id_search));
                    break;
                    //Enrool student into specific course
                    case 10:
                        Console.WriteLine("Enter the student_id  ");
                        string stu_id = Console.ReadLine();
                        if (Check_vaild_integer(stu_id) == 0) break;
                        Console.WriteLine("Enter the course id  ");
                        string course_iddd = Console.ReadLine();
                        if(Check_vaild_integer(course_iddd)==0) break;
                        school.Enroll(Check_vaild_integer(stu_id), Check_vaild_integer(course_iddd));
                    break;
                    //Exit system
                    case 11:
                        Console.WriteLine("Good bye!!!!!!!!!!!!! >>>>>> ( Press the enter button)");
                        Environment.Exit(0);
                    break;
                    //clear lists
                    case 12:
                        Clearlist();
                        Console.WriteLine("Choose a number from list");
                        string numms = Console.ReadLine();
                        if (Check_vaild_integer(numms) == 0) break;
                        school.Clear(Check_vaild_integer(numms));
                        break;
                    //Check_thestudent_enrolled_in_specific_course
                    case 13:
                        Console.WriteLine("-----check student enrooled into spacific course\n Enter the student_id  ");
                        string checkstudent_id = Console.ReadLine();
                        if (Check_vaild_integer(checkstudent_id) == 0) break;
                        Console.WriteLine("Enter the course id  ");
                        string checkcourse_id = Console.ReadLine();
                        if (Check_vaild_integer(checkcourse_id) == 0) break;
                        school.Check_thestudent_enrolled_in_specific_course(Check_vaild_integer(checkstudent_id), Check_vaild_integer(checkcourse_id));
                        break;
                    //return instructorname and coursename 
                    case 14:
                        school.instruvtorsname_bycoursename();
                        break;
                    //defult
                    default:
                        Console.WriteLine("#Ooops!!!!!! >> Input Out Of Scope");
                    break;
                }

            }
        }
        //check string input vaild or not 
        public static string Check_vaild_string(string name )
        {
            if (string.IsNullOrEmpty(name) || int.TryParse(name, out _))
            {
                Console.WriteLine("Invaild Number Maybe Input Is Empty Or Int");
                return "";
            }
            return name;
        }
        //check integer input vaild or not 
        public static int Check_vaild_integer(String number)
        {
            if (number == null || !int.TryParse(number, out int numidd)|| number.Length>6)
            {
                Console.WriteLine($"Sorry your input may be empty or string or length of {number} > 10 this is invalid");
                return 0;
            }
            return numidd;
        }
        //clear list
        public static void Clearlist()
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("1>> Student List");
            Console.WriteLine("2>> courses List");
            Console.WriteLine("3>> Instructors List");
            Console.WriteLine("--------------------------");
        }
        //main list
        public static void Reapeat()
        {
            Console.WriteLine("1. Add Instructor");
            Console.WriteLine("2. Add student");
            Console.WriteLine("3. Add course");
            Console.WriteLine("4. Show All Students");
            Console.WriteLine("5. Show All Courses");
            Console.WriteLine("6. Show All Instructors");
            Console.WriteLine("7. find the student using id");
            Console.WriteLine("8. find the course using id");
            Console.WriteLine("9. find the instructor using id");
            Console.WriteLine("10.enroll student in course");
            Console.WriteLine("11.exit");
            Console.WriteLine("12.Clear");
            Console.WriteLine("13.Check_thestudent_enrolled_in_specific_course");
            Console.WriteLine("14.return instructorname and coursename");
            Console.WriteLine("----------------------");
        }
    }
}