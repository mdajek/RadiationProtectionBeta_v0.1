using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadiationProtection
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }

        public Person(string firstName, string lastName, int age, double weight, double height)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Weight = weight;
            Height = height;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}, Wiek: {Age}, Masa: {Weight}kg, Wzrost: {Height}cm";
        }
    }
}
