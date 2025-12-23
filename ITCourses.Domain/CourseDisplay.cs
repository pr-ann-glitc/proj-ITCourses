using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CourseDisplay
    {
        public string Name { get; set; }
        public string Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string TeacherName { get; set; }

        // Вычисляемые свойства для привязки в XAML
        public string DayTime => $"{Day}, {StartTime:HH:mm} - {EndTime:HH:mm}";
        public string TeacherInfo => $"Преподаватель: {TeacherName}";
        public string Period => $"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";

        // Флаг активности курса
        public bool IsActive => DateOnly.FromDateTime(DateTime.Today) <= EndDate;
    }
}

