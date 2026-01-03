//1.What is an ORM? - ORM eto Object Relational Mapping to est eto odin iz putey gde mi mozhem ne prosto soedenyat bazu dannix s nawim kodom v C# n ewe mi takzhe mozhem delat migraciyu. To est ORM eto sposob ili texnologiya pozvolyayuwaya nam sozdavat tablici v PostegresSQL pryamo v VS Code ono prevryawaet classi v tablici i properiti v nix kak stolbci etoy tablici.
//2.What is Dapper? - Dapper eto micro-ORM i odin iz chlenov semyi micro-ORMs on pozvolyaet polnostyu kontrolirovat sql komandi (Chego nelzya sdelat v prostom ORM) i pisat znachitelno menwe koda chem v ADO.NET u dapper est svoi preimuwestva on mozhet polnostyu kontrolirovat sql zaprosi no v chistom ORM etogo nelzya sdelat. No ORM minimaliziruet kolichestvo koda.
//3.Does Dapper support .NET Core? - Yes it does.
//4.Does Dapper support C#? da mi mozhem pisat kod C# s ispolzovaniem micro-ORM-a pod nazvaniem Dapper.
//5.Is Dapper an ORM? - Liw chastichno no da Dapper eto micro-ORM.
//6.Dapper Methods - Execute,Query,QueryFirstOrDefault,QuerySingle,QuerySingleOrDefault,QueryMultiple.

using System.Linq.Expressions;
using Domain;
using Infrastructure;

class Program
{
    static void Main(string[] args)
    {
        ApplicationDB_ context = new ApplicationDB_();
        Class_StudentService class_StudentService = new Class_StudentService(context);
        ClassroomService classroomService = new ClassroomService(context);
        ClassService classService = new ClassService(context);
        ParentService parentService = new ParentService(context);
        SchoolService schoolService = new SchoolService(context);
        StudentParentService studentParentService = new StudentParentService(context);
        StudentService studentService = new StudentService(context);
        SubjectService subjectService = new SubjectService(context);
        TeacherService teacherService = new TeacherService(context);
        while (true)
        {
            System.Console.WriteLine("Choose an operation:");
            System.Console.WriteLine(@"
1 - Add Student
2 - Update student's school
3 - Delete student
4 - Get All students
5 - Get student by id
6 - Add teacher
7 - Update teacher's working days
8 - Delete teacher
9 - Get All teachers
10 - Get teacher by id
11 - Add classroom
12 - Update classroom's description
13 - Delete classroom
14 - Get All classrooms
15 - Get classroom by id
16 - Add school
17 - Update school's title
18 - Delete school
19 - Get All schools
20 - Get school by id
21 - Add class
22 - Update class's teacher
23 - Delete class
24 - Get All classes
25 - Get class by id
26 - Add parent
27 - Update parent's phone
28 - Delete parent
29 - Get All parents
30 - Get parent by id
31 - Add class student
32 - Update class student's class
33 - Delete class student
34 - Get All class students
35 - Get class student by id
36 - Add subject
37 - Update subject's term
38 - Delete subject
39 - Get All subjects
40 - Get subject by id
41 - Add student parent
42 - Update student parent's teacher
43 - Delete student parent
44 - Get All students parent
45 - Get student parent by id");
            string? a = Console.ReadLine();
            switch (a)
            {
                case "1":
                    System.Console.WriteLine("Enter your student's code:");
                    string? code = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's full name:");
                    string? name = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's gender:");
                    string? gender = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's date of birth:");
                    DateTime dob = Convert.ToDateTime(Console.ReadLine());
                    System.Console.WriteLine("Enter your student's email:");
                    string? email = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's phone:");
                    string? phone = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's school id:");
                    int id = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("Enter your student's stage:");
                    int stage = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("Enter your student's section:");
                    string? section = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's join date:");
                    DateTime j_d = Convert.ToDateTime(Console.ReadLine());
                    Student student = new Student() { StudentCode = code, FullName = name, Gender = gender, DOB = dob, Email = email, Phone = phone, SchoolId = id, Stage = stage, Section = section, JoinDate = j_d };
                    studentService.AddStudent(student);
                    break;
                case "2":
                    System.Console.WriteLine("Enter id of student that you want to change his(her) school:");
                    int id2 = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("Enter id of new school:");
                    int id3 = Convert.ToInt32(Console.ReadLine());
                    studentService.UpdateStudent(id2, id3);
                    break;
                case "3":
                    System.Console.WriteLine("Enter id of student that you want to delete:");
                    int id4 = Convert.ToInt32(Console.ReadLine());
                    studentService.DeleteStudent(id4);
                    break;
                case "4":
                    var o = studentService.GetAllStudents();
                    foreach (var i in o)
                    {
                        Console.WriteLine(
                        @$"Student's Id: {i.Id}
                    ---
                    Student's Name: {i.FullName}
                    ---
                    Student's code: {i.StudentCode}
                    --- 
                    Student's gender: {i.Gender} 
                    --- 
                    Student's D.O.B.: {i.DOB} 
                    --- 
                    Student's email: {i.Email} 
                    --- 
                    Student's phone: {i.Phone}
                    ---
                    Student's school id: {i.SchoolId} 
                    --- 
                    Student's stage: {i.Stage} 
                    --- 
                    Student's Section: {i.Section} 
                    --- 
                    Student's Is Active: {i.IsActive} 
                    ---
                    Student's join date: {i.JoinDate}"
                        );
                    }
                    break;
                case "5":
                    System.Console.WriteLine("Enter id of student that you want to see:");
                    int id5 = Convert.ToInt32(Console.ReadLine());
                    var w = studentService.GetStudentById(id5);
                    System.Console.WriteLine(@$"
Student's Id: {w.Id}
                    ---
                    Student's Name: {w.FullName}
                    ---
                    Student's code: {w.StudentCode}
                    --- 
                    Student's gender: {w.Gender} 
                    --- 
                    Student's D.O.B.: {w.DOB} 
                    --- 
                    Student's email: {w.Email} 
                    --- 
                    Student's phone: {w.Phone}
                    ---
                    Student's school id: {w.SchoolId} 
                    --- 
                    Student's stage: {w.Stage} 
                    --- 
                    Student's Section: {w.Section} 
                    --- 
                    Student's Is Active: {w.IsActive} 
                    ---
                    Student's join date: {w.JoinDate}");
                    break;
                case "6":
                    System.Console.WriteLine("Enter your student's code:");
                    string? code2 = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's full name:");
                    string? name2 = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's gender:");
                    string? gender2 = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's date of birth:");
                    DateTime dob2 = Convert.ToDateTime(Console.ReadLine());
                    System.Console.WriteLine("Enter your student's email:");
                    string? email2 = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's phone:");
                    string? phone2 = Console.ReadLine();
                    System.Console.WriteLine("Enter your student's school id:");
                    DateTime j_d2 = Convert.ToDateTime(Console.ReadLine());
                    System.Console.WriteLine("Enter your teacher's working days:");
                    int work = Convert.ToInt32(Console.ReadLine());
                    Teacher teacher = new Teacher() { TeacherCode = code2, FullName = name2, Gender = gender2, DOB = dob2, Email = email2, Phone = phone2, JoinDate = j_d2, WorkingDays = work };
                    teacherService.AddTeacher(teacher);
                    break;
                case "7":
                    System.Console.WriteLine("Enter id of teacher that you want to change his(her) working days:");
                    int id7 = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("Enter amount of new working days:");
                    int work2 = Convert.ToInt32(Console.ReadLine());
                    studentService.UpdateStudent(id7, work2);
                    break;
                case "8":
                    System.Console.WriteLine("Enter id of teacher that you want to delete:");
                    int id9 = Convert.ToInt32(Console.ReadLine());
                    teacherService.DeleteTeacher(id9);
                    break;
                case "9":
                    var o2 = teacherService.GetAllTeachers();
                    foreach (var i in o2)
                    {
                        Console.WriteLine(
                        @$"Teacher's Id: {i.Id}
                    ---
                    Teacher's Name: {i.FullName}
                    ---
                    Teacher's code: {i.TeacherCode}
                    --- 
                    Teacher's gender: {i.Gender} 
                    --- 
                    Teacher's D.O.B.: {i.DOB} 
                    --- 
                    Teacher's email: {i.Email} 
                    --- 
                    Teacher's phone: {i.Phone}
                    ---
                    Teacher's Is Active: {i.IsActive} 
                    ---
                    Teacher's join date: {i.JoinDate}
                    ---
                    Teacher's working days: {i.WorkingDays}"
                        );
                    }
                    break;
                case "10":
                    System.Console.WriteLine("Enter id of teacher that you want to see:");
                    int id10 = Convert.ToInt32(Console.ReadLine());
                    var w1 = teacherService.GetTeacherById(id10);
                    System.Console.WriteLine(@$"
Teacher's Id: {w1.Id}
                    ---
                    Teacher's Name: {w1.FullName}
                    ---
                    Teacher's code: {w1.TeacherCode}
                    --- 
                    Teacher's gender: {w1.Gender} 
                    --- 
                    Teacher's D.O.B.: {w1.DOB} 
                    --- 
                    Teacher's email: {w1.Email} 
                    --- 
                    Teacher's phone: {w1.Phone}
                    ---
                    Teacher's Is Active: {w1.IsActive} 
                    ---
                    Teacher's join date: {w1.JoinDate}
                    ---
                    Teacher's working days: {w1.WorkingDays}");
                    break;
                case "11":
                    Console.WriteLine("Enter classroom capacity:");
                    int capacity = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter classroom room type:");
                    string? roomType = Console.ReadLine();
                    Console.WriteLine("Enter classroom description:");
                    string? description = Console.ReadLine();
                    Classroom classroom = new Classroom()
                    { Capacity = capacity, RoomType = roomType, Description = description };
                    classroomService.AddClassroom(classroom);
                    break;
                case "12":
                    Console.WriteLine("Enter id of classroom that you want to change capacity:");
                    int id8 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter new description:");
                    string? newDes = Console.ReadLine();
                    classroomService.UpdateClassroom(id8, newDes);
                    break;
                case "13":
                    Console.WriteLine("Enter id of classroom that you want to delete:");
                    int id11 = Convert.ToInt32(Console.ReadLine());
                    classroomService.DeleteClassroom(id11);
                    break;
                case "14":
                    var classrooms = classroomService.GetAllClassrooms();
                    foreach (var i in classrooms)
                    {
                        Console.WriteLine(
@$"Classroom Id: {i.Id}
---
Capacity: {i.Capacity}
---
Room Type: {i.RoomType}
---
Description: {i.Description}"
                        );
                    }
                    break;
                case "15":
                    Console.WriteLine("Enter id of classroom that you want to see:");
                    int id12 = Convert.ToInt32(Console.ReadLine());
                    var w2 = classroomService.GetClassroomById(id12);
                    System.Console.WriteLine($@"
Classroom Id: {w2.Id}
---
Classroom capacity: {w2.Capacity}
---
Classroom room type: {w2.RoomType}
---
Classroom description: {w2.Description}");
                    break;
                case "16":
                    Console.WriteLine("Enter school title:");
                    string? title = Console.ReadLine();
                    Console.WriteLine("Enter school level count:");
                    int levelCount = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Is school active? true or false:");
                    bool isActive = Convert.ToBoolean(Console.ReadLine());
                    School school = new School()
                    {Title = title,LevelCount = levelCount,IsActive = isActive};
                    schoolService.AddSchool(school);
                    break;
                case "17":
                    Console.WriteLine("Enter id of school that you want to change title:");
                    int id14 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter new school title:");
                    string? Title = Console.ReadLine();
                    Console.WriteLine(schoolService.UpdateSchoolTitle(id14, Title));
                    break;
                case "18":
                    Console.WriteLine("Enter id of school that you want to delete:");
                    int id15 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(schoolService.DeleteSchool(id15));
                    break;
                case "19":
                    var o3 = schoolService.GetAllSchools();
                    foreach (var i in o3)
                    {
                        Console.WriteLine(
@$"School Id: {i.Id}
---
School Title: {i.Title}
---
Level Count: {i.LevelCount}
---
Is Active: {i.IsActive}"
                        );
                    }
                    break;


                case "20":
                    Console.WriteLine("Enter id of school that you want to see:");
                    int id16 = Convert.ToInt32(Console.ReadLine());
                    var o4 = schoolService.GetSchoolById(id16);
                        Console.WriteLine(
 @$"School Id: {o4.Id}
---
School Title: {o4.Title}
---
Level Count: {o4.LevelCount}
---
Is Active: {o4.IsActive}"
                        );
                    break;
                    case "21":
    Console.WriteLine("Enter class name:");
    string? name3 = Console.ReadLine();
    Console.WriteLine("Enter subject id:");
    int subjectId = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter classroom id:");
    int classroomId = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter teacher id:");
    int teacherId = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter section:");
    string? section2 = Console.ReadLine();
    Class clas = new Class(){Name=name3,SubjectId=subjectId,ClassroomId=classroomId,TeacherId=teacherId,Section=section2};
    classService.AddClass(clas);
    break;

case "22":
    Console.WriteLine("Enter id of class that you want to change teacher:");
    int id21 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter new teacher id:");
    int newTeacherId = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(classService.UpdateClass(id21,newTeacherId));
    break;

case "23":
    Console.WriteLine("Enter id of class that you want to delete:");
    int id22 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(classService.DeleteClass(id22));
    break;

case "24":
    var classes = classService.GetAllClasses();
    foreach (var i in classes)
    {
        Console.WriteLine(@$"Class Id: {i.Id}
---
Class Name: {i.Name}
---
Subject Id: {i.SubjectId}
---
Classroom Id: {i.ClassroomId}
---
Teacher Id: {i.TeacherId}
---
Section: {i.Section}");
    }
    break;

case "25":
    Console.WriteLine("Enter id of class that you want to see:");
    int id24 = Convert.ToInt32(Console.ReadLine());
    var o5 = classService.GetClassById(id24);
    Console.WriteLine(@$"Class Id: {o5.Id}
---
Class Name: {o5.Name}
---
Subject Id: {o5.SubjectId}
---
Classroom Id: {o5.ClassroomId}
---
Teacher Id: {o5.TeacherId}
---
Section: {o5.Section}");
    break;
    case "26":
    Console.WriteLine("Enter parent code:");
    string? code3 = Console.ReadLine();
    Console.WriteLine("Enter parent full name:");
    string? name4 = Console.ReadLine();
    Console.WriteLine("Enter parent email:");
    string? email3 = Console.ReadLine();
    Console.WriteLine("Enter parent phone:");
    string? phone3 = Console.ReadLine();
    Parent parent = new Parent(){ParentCode=code3,FullName=name4,Email=email3,Phone=phone3};
    parentService.AddParent(parent);
    break;

case "27":
    Console.WriteLine("Enter id of parent that you want to change phone:");
    int id27 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter new phone:");
    string? newPhone = Console.ReadLine();
    Console.WriteLine(parentService.UpdateParent(id27,newPhone));
    break;

case "28":
    Console.WriteLine("Enter id of parent that you want to delete:");
    int id28 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(parentService.DeleteParent(id28));
    break;

case "29":
    var parents = parentService.GetAllParents();
    foreach (var i in parents)
    {
        Console.WriteLine(@$"Parent Id: {i.Id}
---
Parent Code: {i.ParentCode}
---
Parent Full Name: {i.FullName}
---
Email: {i.Email}
---
Phone: {i.Phone}");
    }
    break;

case "30":
    Console.WriteLine("Enter id of parent that you want to see:");
    int id30 = Convert.ToInt32(Console.ReadLine());
    var o6 = parentService.GetParentById(id30);
    Console.WriteLine(@$"Parent Id: {o6.Id}
---
Parent Code: {o6.ParentCode}
---
Parent Full Name: {o6.FullName}
---
Email: {o6.Email}
---
Phone: {o6.Phone}");
    break;
    case "31":
    Console.WriteLine("Enter class id:");
    int classId31 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter student id:");
    int studentId31 = Convert.ToInt32(Console.ReadLine());
    ClassStudent classStudent = new ClassStudent(){ClassId=classId31,StudentId=studentId31};
    class_StudentService.AddClassStudent(classStudent);
    break;

case "32":
    Console.WriteLine("Enter id of class_student that you want to change class:");
    int id32 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter new class id:");
    int newClassId = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(class_StudentService.UpdateClassStudent(id32,newClassId));
    break;

case "33":
    Console.WriteLine("Enter id of class_student that you want to delete:");
    int id33 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(class_StudentService.DeleteClassStudent(id33));
    break;

case "34":
    var classStudents = class_StudentService.GetAllClassStudents();
    foreach (var i in classStudents)
    {
        Console.WriteLine(@$"ClassStudent Id: {i.ClassStudentId}
---
Class Id: {i.ClassId}
---
Student Id: {i.StudentId}");
    }
    break;

case "35":
    Console.WriteLine("Enter id of class_student that you want to see:");
    int id35 = Convert.ToInt32(Console.ReadLine());
    var o7 = class_StudentService.GetClassStudentById(id35);
    Console.WriteLine(@$"ClassStudent Id: {o7.ClassStudentId}
---
Class Id: {o7.ClassId}
---
Student Id: {o7.StudentId}");
    break;
    case "36":
    Console.WriteLine("Enter subject title:");
    string? title36 = Console.ReadLine();
    Console.WriteLine("Enter school id:");
    int schoolId36 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter stage:");
    int stage36 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter term:");
    int term36 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter carry mark:");
    int carryMark36 = Convert.ToInt32(Console.ReadLine());
    Subject subject = new Subject(){Title=title36,SchoolId=schoolId36,Stage=stage36,Term=term36,CarryMark=carryMark36};
    subjectService.AddSubject(subject);
    break;

case "37":
    Console.WriteLine("Enter id of subject that you want to change term:");
    int id37 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter new term:");
    int newTerm = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(subjectService.UpdateSubject(id37,newTerm));
    break;

case "38":
    Console.WriteLine("Enter id of subject that you want to delete:");
    int id38 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(subjectService.DeleteSubject(id38));
    break;

case "39":
    var subjects = subjectService.GetAllSubjects();
    foreach (var i in subjects)
    {
        Console.WriteLine(@$"Subject Id: {i.Id}
---
Title: {i.Title}
---
School Id: {i.SchoolId}
---
Stage: {i.Stage}
---
Term: {i.Term}
---
Carry Mark: {i.CarryMark}");
    }
    break;

case "40":
    Console.WriteLine("Enter id of subject that you want to see:");
    int id40 = Convert.ToInt32(Console.ReadLine());
    var o8 = subjectService.GetSubjectById(id40);
    Console.WriteLine(@$"Subject Id: {o8.Id}
---
Title: {o8.Title}
---
School Id: {o8.SchoolId}
---
Stage: {o8.Stage}
---
Term: {o8.Term}
---
Carry Mark: {o8.CarryMark}");
    break;
    





            }
        }
    }
}