using System;

namespace Serquiña.SE.Inheritance._6._1
{
    public class Teacher : Person
    {
        public string EmployeeID { get; set; }
        public string Subject { get; set; }
        public string School { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // tawag Person info
            Console.WriteLine($"Employee ID: {EmployeeID}");
            Console.WriteLine($"Subject: {Subject}");
            Console.WriteLine($"School: {School}");
        }
    }
}
