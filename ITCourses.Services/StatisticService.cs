using ClassesLibr;
using Data.Interfaces;
using Domain;
using Domain.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITCourses.Services
{
    public class StatisticService
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly ITeachersRepository _teachersRepository;
        public StatisticService(ICoursesRepository coursesRepository, ITeachersRepository teachersRepository)
        {
            _coursesRepository = coursesRepository;
            _teachersRepository = teachersRepository;
        }
        public List<CourseStatisticItem> GetCoursesByStatus(CourseFilter filter)
        {
            var allCourses = _coursesRepository.GetAll(filter ?? CourseFilter.Empty);
            DateOnly statusDate = DateOnly.FromDateTime(DateTime.Now);
            if (filter?.EndDate.HasValue == true)
            {
                statusDate = filter.EndDate.Value;
            }
            else if (filter?.StartDate.HasValue == true)
            {
                statusDate = filter.StartDate.Value;
            }
            return allCourses
                .GroupBy(c => c.GetStatusOnDate(statusDate))
                .Select(g => new CourseStatisticItem
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .OrderBy(s => s.Status)
                .ToList();
        }
        
        public List<TeacherStatisticItem> GetTeachersCourseStatistics(TeacherFilter filter)
        {
            var allTeachers = _teachersRepository.GetAllTeachers(TeacherFilter.Empty);

            var filteredTeachers = allTeachers;
            if (filter.SelectedTeachersID != null && filter.SelectedTeachersID.Any())
            {
                filteredTeachers = filteredTeachers.Where(t => filter.SelectedTeachersID.Contains(t.ID)).ToList();
            }

            return filteredTeachers
                .Select(teacher => new TeacherStatisticItem
                {
                    TeacherID = teacher.ID,
                    TeacherName = $"{teacher.Surname} {teacher.Name}",
                    CourseCount = teacher.Courses?.Count ?? 0
                })
                .OrderByDescending(t => t.CourseCount)
                .ThenBy(t => t.TeacherName)
                .ToList();
        }
    } 
}
