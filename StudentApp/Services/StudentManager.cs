using StudentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp.Services
{
    public class StudentManager : IStudentService
    {
        private readonly List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void RemoveStudent(int index)
        {
            if (index >= 0 && index < students.Count)
                students.RemoveAt(index);
        }

        public void UpdateStudent(int index, Student updatedStudent)
        {
            if (index >= 0 && index < students.Count)
                students[index] = updatedStudent;
        }

        public List<Student> GetAllStudents()
        {
            return new List<Student>(students);
        }

        public List<Student> FilterBySpecialty(string specialty)
        {
            return students
                .Where(s => s.Specialty.ToLower() == specialty.ToLower())
                .ToList();
        }

        public List<Student> SortByGrade(bool descending)
        {
            return descending
                ? students.OrderByDescending(s => s.Grade).ToList()
                : students.OrderBy(s => s.Grade).ToList();
        }
    }
}
