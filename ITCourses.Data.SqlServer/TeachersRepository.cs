using Data.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ITCourses.Data.SqlServer
{
    public class TeachersRepository : ITeachersRepository
    {
        private readonly ITCoursesDbContext _context;
        public TeachersRepository(ITCoursesDbContext context)
        {
            _context = context;
        }
        public void AddNewTeacher(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }
        public Teacher GetByID(int id)
        {
            return _context.Teachers.Find(id);
        }

        public bool Update(Teacher teacher)
        {
            var existing = _context.Teachers.Find(teacher.ID);
            if (existing == null) return false;
            existing.CopyFrom(teacher);
            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher == null) return false;
            if (teacher.Courses != null && teacher.Courses.Any())
            {
                return false;
            }
            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
            return true;
        }
        public List<Teacher> GetAllTeachers(TeacherFilter filter)
        {
            var query = _context.Teachers.AsQueryable();

            if (filter.SelectedTeachersID != null && filter.SelectedTeachersID.Any())
            {
                query = query.Where(t => filter.SelectedTeachersID.Contains(t.ID));
            }

            return query.ToList();
        }
    }
}
