using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadiationProtectionBeta_v0._1
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public string Job { get; set; }

        public Person(string firstName, string lastName, int age, double weight, double height, string job)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Weight = weight;
            Height = height;
            Job = job;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}, Wiek: {Age}, Masa: {Weight}kg, Wzrost: {Height}cm, Zawód: {Job}";
        }
    }
}