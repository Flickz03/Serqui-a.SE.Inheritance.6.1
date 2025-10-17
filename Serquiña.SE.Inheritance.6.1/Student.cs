using System;

namespace Serquiña.SE.Inheritance._6._1
{
    public class Student : Person
    {
        public string StudentID { get; set; }
        public string GradeLevel { get; set; }
        public string School { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Call info foo
            Console.WriteLine($"Student ID: {StudentID}");
            Console.WriteLine($"Grade Level: {GradeLevel}");
            Console.WriteLine($"School: {School}");
        }
    }
}
