using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp.Models
{
    public class Student
    {
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public double Grade { get; set; }

        public Student(string fullName, string specialty, double grade)
        {
            FullName = fullName;
            Specialty = specialty;
            Grade = grade;
        }

        public override string ToString()
        {
            return $"{FullName} - {Specialty} - {Grade}";
        }
    }
}
