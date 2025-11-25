using Domain;
using System;

namespace ClassesLibr
{

    public class Course
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public Teacher Teacher { get; set; }
        public DateOnly DateCreate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        private DateOnly startDate = DateOnly.FromDateTime(DateTime.Now);
        public DateOnly StartDate
        {
            get => startDate;
            set
            {
                startDate = value;
                CalculateEndDate();
            }
        }

        public DateOnly EndDate { get; private set; }

        private int duration;
        public int Duration
        {
            get => duration;
            set
            {
                duration = value;
                CalculateEndDate();
            }
        }

        public string Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();
        public int MaxStudents { get; set; }
        public string Description { get; set; }

        private CourseStatus status = CourseStatus.Created;
        public CourseStatus Status => GetStatusOnDate(DateOnly.FromDateTime(DateTime.Now));

        public Course()
        {
            Students = new List<Student>();
            CalculateEndDate();
        }

        public Course(string name, Teacher teacher, DateOnly startDate, int duration, string day, TimeOnly startTime, TimeOnly endTime, int maxStudents, string description)
        {
            Name = name;
            Teacher = teacher;
            StartDate = startDate;
            Duration = duration;
            Day = day;
            StartTime = startTime;
            EndTime = endTime;
            MaxStudents = maxStudents;
            Description = description;
            Students = new List<Student>(maxStudents);
        }

        private void CalculateEndDate()
        {
            if (Duration > 0)
            {
                EndDate = StartDate.AddMonths(Duration);
            }
            else
            {
                EndDate = StartDate;
            }
        }

        public CourseStatus GetStatusOnDate(DateOnly date)
        {
            if (date > EndDate)
                return CourseStatus.Done;
            else if (date >= StartDate)
                return CourseStatus.InProgress;
            else
                return CourseStatus.Created;
        }
    }
}
