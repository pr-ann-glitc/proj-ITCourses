using ClassesLibr;
using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для AddOrEditTeacherWindow.xaml
    /// </summary>
    public partial class AddOrEditTeacherWindow : Window
    {
        private ITeachersRepository _teachersRepository;
        private Teacher _teacherToEdit = new Teacher();
        private string _mode;

        public AddOrEditTeacherWindow(ITeachersRepository teachersRepository, string mode)
        {
            InitializeComponent();
            _teachersRepository = teachersRepository;
            _mode = mode;
        }
        public AddOrEditTeacherWindow(ITeachersRepository teachersRepository, Teacher teacher, string mode)
        {
            InitializeComponent();
            _teachersRepository = teachersRepository;
            _teacherToEdit = teacher;
            _mode = mode;
            LoadTeacherData();
        }
        public void LoadTeacherData()
        {
            TeacherSurnameTextBox.Text = _teacherToEdit.Surname;
            TeacherNameTextBox.Text = _teacherToEdit.Name;
            TeacherEmailTextBox.Text = _teacherToEdit.Email;
            TeacherEducationTextBox.Text = _teacherToEdit.Education;
        }

        private bool FindErrors()
        {
            if (string.IsNullOrWhiteSpace(TeacherSurnameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели фамилию преподавателя!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                TeacherSurnameTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(TeacherNameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели имя преподавателя!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                TeacherNameTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(TeacherEmailTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели почту преподавателя!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                TeacherEmailTextBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(TeacherEducationTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели образование преподавателя!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                TeacherEducationTextBox.Focus();
                return false;
            }
            return true;
        }
        private void CancelCreateOrEdit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void CreateOrEditTeacher_Click(object sender, RoutedEventArgs e)
        {
            switch (_mode)
            {
                case "add":
                    try
                    {
                        if (!FindErrors()) return;

                        Teacher teacher = new Teacher
                        (
                            TeacherSurnameTextBox.Text,
                            TeacherNameTextBox.Text,
                            TeacherEmailTextBox.Text,
                            TeacherEducationTextBox.Text
                        );

                        _teachersRepository.AddNewTeacher(teacher);
                        MessageBox.Show($"Преподаватель {teacher.Surname} {teacher.Name} успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при добавлении преподавателя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
                case "edit":
                    try
                    {
                        if (!FindErrors()) return;
                        _teacherToEdit.Surname = TeacherSurnameTextBox.Text;
                        _teacherToEdit.Name = TeacherNameTextBox.Text;
                        _teacherToEdit.Email = TeacherEmailTextBox.Text;
                        _teacherToEdit.Education = TeacherEducationTextBox.Text;

                        if (_teachersRepository.Update(_teacherToEdit))
                        {
                            MessageBox.Show($"Преподаватель {_teacherToEdit.Surname} {_teacherToEdit.Name} успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при обновлении информации о преподавателе!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при редактировании преподавателя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
            }
        }
    }
}
