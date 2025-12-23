using Data.Interfaces;
using Domain;
using System.Windows;
using System.Windows.Controls;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для PaymentWindow.xaml
    /// </summary>
    public partial class PaymentWindow : Window
    {

        private readonly IStudentsRepository _studentsRepository;
        private readonly int _studentId;
        private Student _student;

        public string StudentName { get; set; }

        public PaymentWindow(int studentId, IStudentsRepository studentsRepository)
        {
            InitializeComponent();
            DataContext = this;

            _studentId = studentId;
            _studentsRepository = studentsRepository;

            LoadStudentData();
        }

        private void LoadStudentData()
        {
            _student = _studentsRepository.GetByID(_studentId);
            StudentFullName.Text = _student.SeeAllStudents;
            if (_student == null)
            {
                MessageBox.Show("Студент не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }

            if (_student.PaymentDetails != null)
            {
                CardNumberTextBox.Text = _student.PaymentDetails.CardNumber;
                ExpirationTextBox.Text = _student.PaymentDetails.ExpirationDate.ToString("MM/yy");
                CVVTextBox.Text = _student.PaymentDetails.CVV.ToString();

                if (_student.PaymentDetails.SubscriptionStatus == SubscriptionStatus.Yes)
                {
                    MessageTextBlock.Text = "Подписка уже оплачена";
                    MessageTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    MessageTextBlock.Text = "Подписка не оплачена. Заполните данные для оплаты.";
                    MessageTextBlock.Foreground = System.Windows.Media.Brushes.Orange;
                }
            }
            else
            {
                MessageTextBlock.Text = "Заполните данные карты для оплаты подписки";
                MessageTextBlock.Foreground = System.Windows.Media.Brushes.Blue;
            }
        }

        private bool FindErrors()
        {
            if (string.IsNullOrWhiteSpace(CardNumberTextBox.Text))
            {
                MessageBox.Show("Вы не ввели номер карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CardNumberTextBox.Clear();
                CardNumberTextBox.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(ExpirationTextBox.Text))
            {
                MessageBox.Show("Вы не ввели срок действия карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ExpirationTextBox.Clear();
                ExpirationTextBox.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(CVVTextBox.Text))
            {
                MessageBox.Show("Вы не ввели CVV карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CVVTextBox.Clear();
                CVVTextBox.Focus();
                return false;
            }
            if (CardNumberTextBox.Text.Length != 16)
            {
                MessageBox.Show("Неверный ввод номера карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CardNumberTextBox.Clear();
                CardNumberTextBox.Focus();
                return false;
            }
            if (!DateTime.TryParseExact(ExpirationTextBox.Text, "MM/yy",
                null, System.Globalization.DateTimeStyles.None, out DateTime expirationDate))
            {
                MessageBox.Show("Неверный формат даты. Используйте MM/YY", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ExpirationTextBox.Clear();
                ExpirationTextBox.Focus();
                return false;
            }

            if (!int.TryParse(CVVTextBox.Text, out int cvv) || cvv < 100 || cvv > 999)
            {
                MessageBox.Show("CVV должен быть 3-значным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                CVVTextBox.Clear();
                CVVTextBox.Focus();
                return false;
            }
            return true;
        }


        private void PayButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!FindErrors()) return;

                var paymentDetails = _student.PaymentDetails;
                var expirationDate = DateTime.ParseExact(ExpirationTextBox.Text, "MM/yy",
                null, System.Globalization.DateTimeStyles.None);
                var cvv = int.Parse(CVVTextBox.Text);
                if (paymentDetails == null)
                {
                    paymentDetails = new StudentsPaymentDetails
                    {
                        StudentID = _studentId,
                        CardNumber = CardNumberTextBox.Text.Replace(" ", ""),
                        ExpirationDate = DateOnly.FromDateTime(expirationDate),
                        CVV = cvv,
                        SubscriptionStatus = SubscriptionStatus.Yes 
                    };

                    _student.PaymentDetails = paymentDetails;
                }
                else
                {
                    paymentDetails.CardNumber = CardNumberTextBox.Text.Replace(" ", "");
                    paymentDetails.ExpirationDate = DateOnly.FromDateTime(expirationDate);
                    paymentDetails.CVV = cvv;
                    paymentDetails.SubscriptionStatus = SubscriptionStatus.Yes;
                }

                _studentsRepository.Update(_student);

                MessageBox.Show("Подписка успешно оплачена!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оплате: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

