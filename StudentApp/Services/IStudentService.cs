using StudentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp.Services
{
    public interface IStudentService
    {
        void AddStudent(Student student);
        void RemoveStudent(int index);
        void UpdateStudent(int index, Student updatedStudent);
        List<Student> GetAllStudents();
        List<Student> FilterBySpecialty(string specialty);
        List<Student> SortByGrade(bool descending);
    }
}
