using System;

namespace Serquiña.SE.Inheritance._6._1
{
    public class Person
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTime Birthday { get; set; }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Full Name: {FirstName} {MiddleName} {LastName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Birthday: {Birthday.ToShortDateString()}");
        }

        public virtual void DisplayAge()
        {
            int age = DateTime.Now.Year - Birthday.Year;
            if (DateTime.Now.DayOfYear < Birthday.DayOfYear)
            {
                age--;
            }
            Console.WriteLine($"Age: {age}");
        }
    }
}
