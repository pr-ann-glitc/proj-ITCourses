using ClassesLibr;
using Data.Interfaces;

namespace Data.InMemory
{
    public class InMemoryCourses : ICoursesRepository
    {
        private readonly List<Course> _courses;
        private static int _nId = 1;

        public InMemoryCourses() 
        {
            _courses = new List<Course>();
        }

        public void AddNewCourse(Course course)
        {
            course.ID = _nId++;
            if (course != null)
                _courses.Add(course);
        }

        public Course GetByID(int id)
        {
            return _courses.FirstOrDefault(c => c.ID == id);
        }

        public List<Course> GetAll()
        {
            return _courses.ToList();
        }

        public bool Update(Course course) 
        {
            if (course == null) return false;
            int index = _courses.FindIndex(c => c.ID == course.ID);
            if (index >= 0)
            {
                _courses[index].Name = course.Name;
                _courses[index].Teacher = course.Teacher;
                _courses[index].StartDate = course.StartDate;
                _courses[index].Duration = course.Duration;
                _courses[index].MaxStudents = course.MaxStudents;
                _courses[index].Description = course.Description;
                return true;
            }
            return false;
        }

        public bool Delete(int id) 
        {
            int index = _courses.FindIndex(c => c.ID == id);
            if (index >= 0)
            {
                var courseToDelete = _courses[index];

                // УДАЛЯЕМ КУРС ИЗ СПИСКА КУРСОВ ПРЕПОДАВАТЕЛЯ
                if (courseToDelete.Teacher != null)
                {
                    courseToDelete.Teacher.Courses.Remove(courseToDelete);
                }

                _courses.RemoveAt(index);
                return true;
            }
            return false;
        }
    }
}
