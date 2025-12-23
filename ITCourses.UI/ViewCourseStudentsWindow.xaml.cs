using Data.Interfaces;
using Domain;
using System.Windows;

namespace ITCourses.UI
{
    /// <summary>
    /// Логика взаимодействия для ViewCourseStudentsWindow.xaml
    /// </summary>
    public partial class ViewCourseStudentsWindow : Window
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IStudentsRepository _studentsRepository;
        private List<Student> _students;
        private Course? _course;

        public List<Student> ListOfStudents
        {
            get { return _students; }
        }

        public ViewCourseStudentsWindow(Course course, IStudentsRepository studentsRepository)
        {
            InitializeComponent();
            DataContext = this;
            _course = course;
            _studentsRepository = studentsRepository;
            _students = _studentsRepository.GetAllStudents().Where(student => student.StudentsAndCourses.Any(sc => sc.CourseID == course.ID)).ToList();

            LoadData(course);
        }

        private void LoadData(Course course)
        {
            NameCourse.Text = course.Name;
            TeacherCourseTextBlock.Text = $"Преподаватель курса - {course.Teacher.FullName}";
            DurationTextBlock.Text = $"Курс активен с {course.StartDate} по {course.EndDate}";
            DescriptionTextBlock.Text = course.Description;
            InfoTextBlock.Text = $"Занятие проходит 1 раз в неделю - {course.Day} с {course.StartTime} до {course.EndTime}";
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
