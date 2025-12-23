using Data.Interfaces;
using Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ITCourses.Data.SqlServer
{
    public class CoursesRepository : ICoursesRepository
    {
        private readonly ITCoursesDbContext _context;

        public CoursesRepository(ITCoursesDbContext context)
        {
            _context = context;
        }

        public void AddNewCourse(Course course)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        public Course GetByID(int id)
        {
            return _context.Courses.Include(c => c.Teacher)
            .Include(c => c.StudentsAndCourses).FirstOrDefault(c => c.ID == id);
        }
        public bool Update(Course course)
        {
            var existing = _context.Courses.Find(course.ID);
            if (existing == null) return false;
            existing.CopyFrom(course);
            _context.SaveChanges();
            return true;
        }
        public bool AddStudentToCourse(StudentsAndCourses studentCourse)
        {
            var course = _context.Courses
                .Include(c => c.StudentsAndCourses)
                .FirstOrDefault(c => c.ID == studentCourse.CourseID);

            if (course == null) return false;

            int currentStudents = course.StudentsAndCourses.Count;

            if (currentStudents >= course.MaxStudents) return false;

            bool alreadyExists = course.StudentsAndCourses
                .Any(sc => sc.StudentID == studentCourse.StudentID);

            if (alreadyExists) return false;

            _context.StudentsAndCourses.Add(studentCourse);
            _context.SaveChanges();
            return true;
        }

        public bool RemoveStudentFromCourse(int studentId, int courseId)
        {
            var studentCourse = _context.StudentsAndCourses
                .FirstOrDefault(sc => sc.StudentID == studentId && sc.CourseID == courseId);

            if (studentCourse == null) return false;

            _context.StudentsAndCourses.Remove(studentCourse);
            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return false;
            _context.Courses.Remove(course);
            _context.SaveChanges();
            return true;
        }

        
        public List<Course> GetAll(CourseFilter filter)
        {
            var query = _context.Courses
            .Include(c => c.Teacher) 
            .Include(c => c.StudentsAndCourses)
            .AsQueryable();

            if (filter != null)
            {
                if (filter.Status.HasValue)
                {
                    query = query.Where(c => c.Status == filter.Status.Value);
                }
                if (filter.StartDate.HasValue)
                {
                    query = query.Where(c => c.StartDate >= filter.StartDate.Value);
                }
                if (filter.EndDate.HasValue)
                {
                    query = query.Where(c => c.StartDate <= filter.EndDate.Value);
                }
            }
            return query.ToList();
        }
    }
}
