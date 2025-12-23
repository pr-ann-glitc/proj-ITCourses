using Data.Interfaces;
using Domain;
using System.Windows;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для ListTeachersWindow.xaml
    /// </summary>
    public partial class ListTeachersWindow : Window
    {
        private readonly ITeachersRepository _teachersRepository;
        private string mode = "";
        public ListTeachersWindow(ITeachersRepository teachersRepository)
        {
            InitializeComponent();
            _teachersRepository = teachersRepository;
            UpdateTeachersRepository();
        }
        private void UpdateTeachersRepository()
        {
            ListOfTeachers.ItemsSource = _teachersRepository.GetAllTeachers(TeacherFilter.Empty);
        }

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            mode = "add";
            AddOrEditTeacherWindow addOrEditTeacherWindow = new AddOrEditTeacherWindow(_teachersRepository, mode);
            if (addOrEditTeacherWindow.ShowDialog() == true)
                UpdateTeachersRepository();
        }

        private void EditTeacher_Click(object sender, RoutedEventArgs e)
        {
            mode = "edit";
            if (ListOfTeachers.SelectedItem is Teacher selectedTeacher)
            {
                AddOrEditTeacherWindow addOrEditTeacherWindow = new AddOrEditTeacherWindow(_teachersRepository, selectedTeacher, mode);
                if (addOrEditTeacherWindow.ShowDialog() == true)
                    UpdateTeachersRepository();
            }
            else
            {
                MessageBox.Show("Выберите преподавателя для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }

        private void DeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfTeachers.SelectedItem is Teacher selectedTeacher)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить преподавателя '{selectedTeacher.Surname} {selectedTeacher.Name}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (_teachersRepository.Delete(selectedTeacher.ID))
                    {
                        UpdateTeachersRepository();
                        MessageBox.Show("Преподаватель успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении!\nПроверьте наличие курсов у преподавателя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите преподавателя для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
    }
}
