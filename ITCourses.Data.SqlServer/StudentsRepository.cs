using Data.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITCourses.Data.SqlServer
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly ITCoursesDbContext _context;
        public StudentsRepository(ITCoursesDbContext context)
        {
            _context = context;
        }

        public void AddNewStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public Student GetByID(int id)
        {
            return _context.Students.Include(s => s.StudentsAndCourses).FirstOrDefault(s => s.ID == id);
        }
        public List<Student> GetAllStudents()
        {
            return _context.Students.Include(s => s.StudentsAndCourses).ToList();
        }
        public bool Update(Student student)
        {
            var existing = _context.Students.Find(student.ID);
            if (existing == null) return false;
            existing.CopyFrom(student);
            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return false;
            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }
    }
}
