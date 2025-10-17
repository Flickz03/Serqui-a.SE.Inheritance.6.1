using System;
using Serquiña.SE.Inheritance._6._1;

namespace Serquiña.SE.Inheritance._6._1
{
    public class Program
    {
        public static void Main()
        {
            // Teacher
            Teacher teacher = new Teacher();
            teacher.FirstName = "Nuje";
            teacher.MiddleName = "L.";
            teacher.LastName = "Torila";
            teacher.Address = "Quezon City";
            teacher.Birthday = new DateTime(1985, 3, 8);
            teacher.EmployeeID = "T-001";
            teacher.Subject = "Object Oriented Programming";
            teacher.School = "Saint Mary's University";

            // High School Student
            HighSchoolStudent hsStudent = new HighSchoolStudent();
            hsStudent.FirstName = "Ana";
            hsStudent.MiddleName = "B.";
            hsStudent.LastName = "Lopez";
            hsStudent.Address = "Makati";
            hsStudent.Birthday = new DateTime(2007, 5, 20);
            hsStudent.StudentID = "HS-2001";
            hsStudent.GradeLevel = "Grade 12";
            hsStudent.School = "Makati Science High School";

            // College Student
            CollegeStudent collegeStudent = new CollegeStudent();
            collegeStudent.FirstName = "Juan";
            collegeStudent.MiddleName = "D.";
            collegeStudent.LastName = "Cruz";
            collegeStudent.Address = "Manila";
            collegeStudent.Birthday = new DateTime(2003, 10, 15);
            collegeStudent.StudentID = "CS-3001";
            collegeStudent.GradeLevel = "4th Year";
            collegeStudent.School = "Saint Mary's University";

            Console.WriteLine("=== TEACHER INFO ===");
            teacher.DisplayInfo();
            teacher.DisplayAge();

            Console.WriteLine("\n=== HIGH SCHOOL STUDENT INFO ===");
            hsStudent.DisplayInfo();
            hsStudent.DisplayAge();

            Console.WriteLine("\n=== COLLEGE STUDENT INFO ===");
            collegeStudent.DisplayInfo();
            collegeStudent.DisplayAge();
        }
    }
}
