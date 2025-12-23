using Data.Interfaces;
using Domain;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для ScheduleWindow.xaml
    /// </summary>
    public partial class ScheduleWindow : Window
    {
        private readonly Student _student;
        private ObservableCollection<CourseDisplay> _activeCourses;
        public ObservableCollection<CourseDisplay> ActiveCourses
        {
            get => _activeCourses;
            set
            {
                _activeCourses = value;
                OnPropertyChanged(nameof(ActiveCourses));
            }
        }

        public ScheduleWindow(Student student)
        {
            InitializeComponent();
            DataContext = this;
            _student = student;
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            StudentNameText.Text = _student.SeeAllStudents;
            if (_student.PaymentDetails.SubscriptionStatus != SubscriptionStatus.Yes)
            {
                StudentNameText.Text = _student.SeeAllStudents + "\nВНИМАНИЕ! Курсы станут доступны только после оплаты подписки!";

            }
            var activeCourseItems = _student.StudentsAndCourses
                .Where(sc => sc.Course != null && IsCourseActive(sc.Course))
                .Select(sc => new CourseDisplay
                {
                    Name = sc.Course.Name,
                    Day = sc.Course.Day,
                    StartTime = sc.Course.StartTime,
                    EndTime = sc.Course.EndTime,
                    StartDate = sc.Course.StartDate,
                    EndDate = sc.Course.EndDate,
                    TeacherName = sc.Course.Teacher?.FullName ?? "Не указан"
                })
                .OrderBy(c => GetDayOrder(c.Day))
                .ThenBy(c => c.StartTime)
                .ToList();

            ActiveCourses = new ObservableCollection<CourseDisplay>(activeCourseItems);

            if (!ActiveCourses.Any())
            {
                CoursesListBox.Visibility = Visibility.Collapsed;
                NoCoursesText.Visibility = Visibility.Visible;
            }
            else
            {
                CoursesListBox.Visibility = Visibility.Visible;
                NoCoursesText.Visibility = Visibility.Collapsed;
            }
        }

        private bool IsCourseActive(Course course)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return today <= course.EndDate;
        }

        private int GetDayOrder(string day)
        {
            var dayLower = day.ToLower();
            return dayLower switch
            {
                "понедельник" => 1,
                "вторник" => 2,
                "среда" => 3,
                "четверг" => 4,
                "пятница" => 5,
                "суббота" => 6,
                "воскресенье" => 7,
                _ => 8
            };
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}