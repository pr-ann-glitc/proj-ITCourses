using Data.Interfaces;
using Domain;
using System.Windows;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditStudentWindow.xaml
    /// </summary>
    public partial class AddOrEditStudentWindow : Window
    {
        private IStudentsRepository _studentsRepository;
        private Student _studentToEdit = new Student();
        private string _mode = "";
        public AddOrEditStudentWindow(IStudentsRepository studentsRepository, string mode)
        {
            InitializeComponent();
            _studentsRepository = studentsRepository;
            _mode = mode;
        }
        public AddOrEditStudentWindow(IStudentsRepository studentsRepository, Student student, string mode)
        {
            InitializeComponent();
            _studentsRepository = studentsRepository;
            _studentToEdit = student;
            _mode = mode;
            LoadStudentData();
        }
        public void LoadStudentData()
        {
            StudentSurnameTextBox.Text = _studentToEdit.Surname;
            StudentNameTextBox.Text = _studentToEdit.FirstName;
            StudentLastNameTextBox.Text = _studentToEdit.LastName;
            StudentEmailTextBox.Text = _studentToEdit.Email;
            StudentPhoneNumberTextBox.Text = _studentToEdit.PhoneNumber;
        }
        private bool FindErrors()
        {
            if (string.IsNullOrWhiteSpace(StudentSurnameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели фамилию студента!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StudentSurnameTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(StudentNameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели имя студента!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StudentNameTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(StudentLastNameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели отчество студента!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StudentLastNameTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(StudentEmailTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели почту студента!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StudentEmailTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(StudentPhoneNumberTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели номер телефона студента!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StudentPhoneNumberTextBox.Focus();
                return false;
            }
            return true;
        }
        private void CreateOrEditStudent_Click(object sender, RoutedEventArgs e)
        {
            switch (_mode)
            {
                case "add":
                    try
                    {
                        if (!FindErrors()) return;

                        Student student = new Student
                        (
                            StudentSurnameTextBox.Text,
                            StudentNameTextBox.Text,
                            StudentLastNameTextBox.Text,
                            StudentPhoneNumberTextBox.Text,
                            StudentEmailTextBox.Text
                        );
                       var paymentDetails = new StudentsPaymentDetails
                        {
                            StudentID = student.ID,
                            CardNumber = "0000000000000000",
                            ExpirationDate = DateOnly.Parse("01/01/0001"),
                            CVV = 001,
                            SubscriptionStatus = SubscriptionStatus.No
                        };
                        student.PaymentDetails = paymentDetails;
                        _studentsRepository.AddNewStudent(student);
                        MessageBox.Show($"Студент {student.Surname} {student.FirstName} {student.LastName} успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при добавлении студента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
                case "edit":
                    try
                    {
                        if (!FindErrors()) return;
                        _studentToEdit.Surname = StudentSurnameTextBox.Text;
                        _studentToEdit.FirstName = StudentNameTextBox.Text;
                        _studentToEdit.LastName = StudentLastNameTextBox.Text;
                        _studentToEdit.Email = StudentEmailTextBox.Text;
                        _studentToEdit.PhoneNumber = StudentPhoneNumberTextBox.Text;

                        if (_studentsRepository.Update(_studentToEdit))
                        {
                            MessageBox.Show($"Студент {_studentToEdit.Surname} {_studentToEdit.FirstName} {_studentToEdit.LastName} успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при обновлении информации о студенте!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при редактировании студента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
            }
        }

        private void CancelCreateOrEdit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
