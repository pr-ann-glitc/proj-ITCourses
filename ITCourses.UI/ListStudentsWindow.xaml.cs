using Domain;
using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для ListStudentsWindow.xaml
    /// </summary>
    public partial class ListStudentsWindow : Window
    {
        private readonly IStudentsRepository _studentsRepository;
        private string mode = "";
        public ListStudentsWindow(IStudentsRepository studentsRepository)
        {
            _studentsRepository = studentsRepository;
            InitializeComponent();
            UpdateStudentsRepository();
        }
        private void UpdateStudentsRepository()
        {
            ListOfStudents.ItemsSource = _studentsRepository.GetAllStudents();
        }
        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            mode = "add";
            AddOrEditStudentWindow addOrEditStudentWindow = new AddOrEditStudentWindow(_studentsRepository, mode);
            if (addOrEditStudentWindow.ShowDialog() == true)
                UpdateStudentsRepository();
        }

        private void EditStudent_Click(object sender, RoutedEventArgs e)
        {
            mode = "edit";
            if (ListOfStudents.SelectedItem is Student selectedStudent)
            {
                AddOrEditStudentWindow addOrEditStudentWindow = new AddOrEditStudentWindow(_studentsRepository, selectedStudent, mode);
                    if (addOrEditStudentWindow.ShowDialog() == true)
                        UpdateStudentsRepository();
            }
            else
            {
                MessageBox.Show("Выберите студента для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

            }
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfStudents.SelectedItem is Student selectedStudent)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить студента?'{selectedStudent.Surname} {selectedStudent.FirstName} {selectedStudent.LastName}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (_studentsRepository.Delete(selectedStudent.ID))
                    {
                        UpdateStudentsRepository();
                        MessageBox.Show("Студент успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
