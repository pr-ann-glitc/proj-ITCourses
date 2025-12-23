using Data.Interfaces;
using Domain;
using ITCourses.UI;
using System.Windows;
using System.Windows.Controls;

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

        private void SelectedItem_Grid(object sender, SelectionChangedEventArgs e)
        {
            CreateSchedule.Visibility = ListOfStudents.SelectedItem != null ? Visibility.Visible : Visibility.Collapsed;
            if (ListOfStudents.SelectedItem is Student selectedStudent)
            {
                if (selectedStudent.PaymentDetails != null)
                {
                    Subscription.Visibility =
                        selectedStudent.PaymentDetails.SubscriptionStatus == SubscriptionStatus.No
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                }
                else
                {
                    Subscription.Visibility = Visibility.Visible;
                }
            }
            else
            {
                Subscription.Visibility = Visibility.Collapsed;
            }

        }

        private void CreateScheduleButton_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfStudents.SelectedItem is Student selectedStudent)
            {
                ScheduleWindow scheduleWindow = new ScheduleWindow(selectedStudent);
                scheduleWindow.ShowDialog();

            }
            else
            {
                MessageBox.Show("Выберите студента для просмотра расписания!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SubscriptionButton_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfStudents.SelectedItem is Student selectedStudent)
            {
                PaymentWindow paymentWindow = new PaymentWindow(selectedStudent.ID, _studentsRepository);
                if (paymentWindow.ShowDialog() == true)
                    UpdateStudentsRepository();

            }
            else
            {
                MessageBox.Show("Выберите студента для оплаты подписки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
