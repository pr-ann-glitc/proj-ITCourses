using ClassesLibr;
using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.InMemory
{
    public class InMemoryTeachers : ITeachersRepository
    {
        private readonly List<Teacher> _teachers;
        private static int _nId = 1;

        public InMemoryTeachers()
        {
            _teachers = new List<Teacher>();
        }

        public void AddNewTeacher(Teacher teacher)
        {
            teacher.ID = _nId++;
            if (teacher  != null)
                _teachers.Add(teacher);
        }

        public Teacher GetByID(int id)
        {
            return _teachers.FirstOrDefault(c => c.ID == id);
        }

        public List<Teacher> GetAllTeachers()
        {
            return _teachers.ToList();
        }

        public bool Update(Teacher teacher)
        {
            if (teacher == null) return false;
            int index = _teachers.FindIndex(c => c.ID == teacher.ID);
            if (index >= 0)
            {
                _teachers[index].Surname = teacher.Surname;
                _teachers[index].Name = teacher.Name;
                _teachers[index].Email = teacher.Email;
                _teachers[index].Education = teacher.Education;
                return true;
            }
            return false;
        }

        public bool Delete(int id)
        {
            int index = _teachers.FindIndex(c => c.ID == id);
            if (index >= 0)
            {
                _teachers.RemoveAt(index);
                return true;
            }
            return false;
        }
    }
}

