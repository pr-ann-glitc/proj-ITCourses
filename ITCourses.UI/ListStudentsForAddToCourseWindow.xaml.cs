using Data.Interfaces;
using Domain;
using ITCourses.Domain;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для ListStudentsForAddToCourseWindow.xaml
    /// </summary>
    public partial class ListStudentsForAddToCourseWindow : Window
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

        public ListStudentsForAddToCourseWindow(ICoursesRepository coursesRepository, IStudentsRepository studentsRepository, Course course)
        {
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
            CourseMaxStudents.Text = course.MaxStudents.ToString();
            CourseStudentsCount.Text = _studentsRepository.GetAllStudents()
            .Count(student => student.StudentsAndCourses
                .Any(sc => sc.CourseID == course.ID)).ToString();
            CourseFreeSlots.Text = (_course.MaxStudents - _course.StudentsAndCourses.Count()).ToString();
        }

        private void LoadStudents(Course course)
        {
            var studentsNotOnCourse = _studentsRepository.GetAllStudents()
            .Where(student => !student.StudentsAndCourses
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
                int freePlaces = _course.MaxStudents - _course.StudentsAndCourses.Count;

                if (selectedStudents.Count > freePlaces)
                {
                    MessageBox.Show(
                        $"Вы выбрали {selectedStudents.Count} студентов, " +
                        $"но на курсе свободно только {freePlaces} мест.\n\n" +
                        $"Выберите не более {freePlaces} студентов.",
                        "Недостаточно мест", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                foreach (var student in selectedStudents)
                {
                    try
                    {
                        var studentCourse = new StudentsAndCourses
                        {
                            StudentID = student.ID,
                            CourseID = _course.ID
                        };

                        _coursesRepository.AddStudentToCourse(studentCourse);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при добавлении студента {student.SeeStudent}: {ex.Message}",
                                      "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                MessageBox.Show($"Успешно добавлено {selectedStudents.Count} студентов на курс",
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
