using ClassesLibr;
using Data.Interfaces;
using Domain;
using Domain.Statistics;
using System;
namespace Data.InMemory
{
    public class InMemoryCourses : ICoursesRepository
    {
        public readonly List<Course> _courses;
        private readonly ITeachersRepository _teachersRepository;
        private static int _nId = 1;

        public InMemoryCourses(ITeachersRepository teachersRepository) 
        {
            _teachersRepository = teachersRepository;
            _courses = new List<Course>();
            SeedData();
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

        public List<Course> GetAll(CourseFilter filter)
        {
            var result = _courses.AsEnumerable();

            if (filter != null)
            {
                if (filter.Status.HasValue)
                {
                    result = result.Where(c => c.Status == filter.Status.Value);
                }
                if (filter.StartDate.HasValue)
                {
                    result = result.Where(c => c.StartDate >= filter.StartDate.Value);
                }
                if (filter.EndDate.HasValue)
                {
                    result = result.Where(c => c.StartDate <= filter.EndDate.Value);
                }
            }
            return result.ToList();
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
                _courses[index].Day = course.Day;
                _courses[index].StartTime = course.StartTime;
                _courses[index].EndTime = course.EndTime;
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

                if (courseToDelete.Teacher != null)
                {
                    courseToDelete.Teacher.Courses.Remove(courseToDelete);
                }
                if (courseToDelete.Status == CourseStatus.InProgress)
                {
                    return false;
                }

                _courses.RemoveAt(index);
                return true;
            }
            return false;
        }
        private void SeedData()
        {
            var courseNames = new[]
            {
                "Программирование на C#", "Веб-разработка", "Базы данных",
                "Машинное обучение", "Мобильная разработка", "Тестирование ПО",
                "DevOps практики", "Frontend разработка", "Backend разработка",
                "Data Science", "Кибербезопасность", "UI/UX дизайн",
                "Разработка игр", "Cloud computing", "Blockchain технологии"
            };

            var days = new[]
            {
                "понедельник", "вторник", "среда", "четверг", "пятница", "суббота"
            };

            var descriptions = new[]
            {
                "Интенсивный курс для начинающих",
                "Продвинутый уровень для опытных разработчиков",
                "Практический курс с реальными проектами",
                "Теоретический курс с глубоким погружением",
                "Курс подготовки к сертификации"
            };

            var random = new Random();
            var allTeachers = _teachersRepository.GetAllTeachers(new TeacherFilter());

            for (int i = 0; i < 25; i++)
            {
                var startTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(random.Next(9, 18)));
                var endTime = startTime.Add(TimeSpan.FromHours(random.Next(1, 4)));
                var startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-random.Next(0, 180)));

                var course = new Course
                {
                    ID = _nId++,
                    Name = courseNames[random.Next(courseNames.Length)],
                    Teacher = allTeachers[random.Next(allTeachers.Count)],
                    StartDate = startDate,
                    DateCreate = startDate.AddDays(random.Next(-4, 1)),
                    Duration = random.Next(1, 12),
                    Day = days[random.Next(days.Length)],
                    StartTime = startTime,
                    EndTime = endTime,
                    MaxStudents = random.Next(10, 30),
                    Description = descriptions[random.Next(descriptions.Length)],
                    Students = new List<Student>()
                };

                if (course.Teacher.Courses == null)
                    course.Teacher.Courses = new List<Course>();

                course.Teacher.Courses.Add(course);
                _courses.Add(course);
            }
        }
    }
}
