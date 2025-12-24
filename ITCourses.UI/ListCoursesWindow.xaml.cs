using Data.Interfaces;
using Domain;
using ITCourses.UI;
using System.Windows;
namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для ListCoursesWindow.xaml
    /// </summary>
    public partial class ListCoursesWindow : Window
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly ITeachersRepository _teachersRepository;
        private readonly IStudentsRepository _studentsRepository;
        private string mode = "";

        public ListCoursesWindow(ICoursesRepository coursesRepository, ITeachersRepository teachersRepository, IStudentsRepository studentsRepository)
        {
            InitializeComponent();
            _coursesRepository = coursesRepository;
            _teachersRepository = teachersRepository;
            _studentsRepository = studentsRepository;
            UpdateCourseRepository();
        }

        private void UpdateCourseRepository()
        {
            ListOfCourses.ItemsSource = _coursesRepository.GetAll(CourseFilter.Empty);
        }


        private void AddCourse_Click(object sender, RoutedEventArgs e)
        {
            mode = "add";
            AddOrEditCourseWindow addCourseWindow = new AddOrEditCourseWindow(_coursesRepository, _teachersRepository, _studentsRepository, mode);

            if (addCourseWindow.ShowDialog() == true)
                UpdateCourseRepository();
        }

        private void EditCourse_Click(object sender, RoutedEventArgs e)
        {
            mode = "edit";
            if (ListOfCourses.SelectedItem is Course selectedCourse)
            {
                AddOrEditCourseWindow editWindow = new AddOrEditCourseWindow(_coursesRepository, _teachersRepository, _studentsRepository, selectedCourse, mode);
                if (editWindow.ShowDialog() == true)
                    UpdateCourseRepository();
            }
            else
            {
                MessageBox.Show("Выберите курс для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteCourse_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfCourses.SelectedItem is Course selectedCourse)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить курс '{selectedCourse.Name}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (selectedCourse.Status != CourseStatus.InProgress)
                    {
                        if (_coursesRepository.Delete(selectedCourse.ID))
                        {
                            UpdateCourseRepository();
                            MessageBox.Show("Курс успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при удалении курса!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                        }
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении курса!\nПроверьте статус курса", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите курс для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainMenu mainWindow)
                {
                    mainWindow.Show();
                    break;
                }
            }
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainMenu mainWindow)
                {
                    mainWindow.Show();
                    break;
                }
            }
            this.Close();
        }


        private void AddStudentsToCourse_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfCourses.SelectedItem is Course selectedCourse)
            {
                if (selectedCourse.Status != CourseStatus.Done)
                {
                    ListStudentsForAddToCourseWindow listStudentsForAddToCourse = new ListStudentsForAddToCourseWindow(_coursesRepository, _studentsRepository, selectedCourse);

                    if (listStudentsForAddToCourse.ShowDialog() == true)
                        UpdateCourseRepository();
                }
                else
                {
                    MessageBox.Show("Нельзя добавить студентов на завершенный курс!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                }
            }
            else
            {
                MessageBox.Show("Выберите курс для добавления студентов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }



        private void DeleteStudents_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfCourses.SelectedItem is Course selectedCourse)
            {
                if (selectedCourse.Status != CourseStatus.Done)
                {
                    ListStudentsForDeleteWindow listStudentsForDeleteFromCourse = new ListStudentsForDeleteWindow(_coursesRepository, _studentsRepository, selectedCourse);

                    if (listStudentsForDeleteFromCourse.ShowDialog() == true)
                        UpdateCourseRepository();
                }
                else
                {
                    MessageBox.Show("Нельзя удалить студентов с завершенного курса!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите курс для удаления студентов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SeeStudents_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfCourses.SelectedItem is Course selectedCourse)
            {
                ViewCourseStudentsWindow studentsWindow = new ViewCourseStudentsWindow(selectedCourse, _studentsRepository);
                studentsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите курс для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void SelectedItem_Grid(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            AddStudents.Visibility = ListOfCourses.SelectedItem != null ? Visibility.Visible : Visibility.Collapsed;
            DeleteStudents.Visibility = ListOfCourses.SelectedItem != null ? Visibility.Visible : Visibility.Collapsed;
            SeeInfoOfCourse.Visibility = ListOfCourses.SelectedItem != null ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
