using Data.Interfaces;
using Domain;
using ITCourses.Domain;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace ITCourses.UI
{
    /// <summary>
    /// Логика взаимодействия для ListStudentsForDeleteWindow.xaml
    /// </summary>
    public partial class ListStudentsForDeleteWindow : Window
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IStudentsRepository _studentsRepository;

        private ObservableCollection<StudentDisplay> _students;

        private Course? _course;
        public ObservableCollection<StudentDisplay> ListOfStudents
        {
            get { return _students; }
            set
            {
                _students = value;
                OnPropertyChanged(nameof(ListOfStudents));
            }
        }
        public ListStudentsForDeleteWindow(ICoursesRepository coursesRepository, IStudentsRepository studentsRepository, Course course)
        {
            InitializeComponent();
            InitializeComponent();
            DataContext = this;
            _coursesRepository = coursesRepository;
            _studentsRepository = studentsRepository;
            _course = course;
            LoadData(_course);
            LoadStudents(_course);
        }
        private void LoadData(Course course)
        {
            ForCourseName.Text = course.Name;
            CourseStudentsCount.Text = _studentsRepository.GetAllStudents()
            .Count(student => student.StudentsAndCourses
                .Any(sc => sc.CourseID == course.ID)).ToString();
            CourseFreeSlots.Text = (_course.MaxStudents - _course.StudentsAndCourses.Count()).ToString();
        }
        private void LoadStudents(Course course)
        {
            var studentsNotOnCourse = _studentsRepository.GetAllStudents()
            .Where(student => student.StudentsAndCourses
                .Any(sc => sc.CourseID == course.ID))
            .ToList();

            var studentDisplays = studentsNotOnCourse
            .Select(s => new StudentDisplay(s))
            .ToList();

            ListOfStudents = new ObservableCollection<StudentDisplay>(studentDisplays);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var s in ListOfStudents)
                s.IsSelected = true;
        }

        private void ClearSelect_Click(object sender, RoutedEventArgs e)
        {
            foreach (var s in ListOfStudents)
                s.IsSelected = false;
        }

        private void Cansel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
        private void SaveChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedStudents = ListOfStudents.Where(s => s.IsSelected).ToList();

                if (!selectedStudents.Any())
                {
                    MessageBox.Show("Выберите хотя бы одного студента", "Предупреждение",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }



                foreach (var student in selectedStudents)
                {
                    try
                    {

                        _coursesRepository.RemoveStudentFromCourse(student.ID, _course.ID);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении студента {student.SeeStudent}: {ex.Message}",
                                      "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                MessageBox.Show($"Успешно удалено {selectedStudents.Count} студентов на курс",
                              "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
