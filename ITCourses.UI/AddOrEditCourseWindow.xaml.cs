using Data.Interfaces;
using System.Windows;
using System.Windows.Controls;
using Domain;

namespace UICourses
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditCourseWindow.xaml
    /// </summary>
    public partial class AddOrEditCourseWindow : Window
    {
        private ICoursesRepository _coursesRepository;
        private ITeachersRepository _teachersRepository;
        private IStudentsRepository _studentsRepository;
        private Course _courseToEdit;
        private string _mode;

        public AddOrEditCourseWindow(ICoursesRepository coursesRepository, ITeachersRepository teachersRepository, IStudentsRepository studentsRepository, string mode)
        {
            InitializeComponent();
            _coursesRepository = coursesRepository;
            _teachersRepository = teachersRepository;
            _studentsRepository = studentsRepository;
            _mode = mode;
            TeacherComboBox.ItemsSource = _teachersRepository.GetAllTeachers(TeacherFilter.Empty);
        }
        public AddOrEditCourseWindow(ICoursesRepository coursesRepository, ITeachersRepository teachersRepository, IStudentsRepository studentsRepository, Course courseToEdit, string mode)
        {
            InitializeComponent();
            _coursesRepository = coursesRepository;
            _teachersRepository = teachersRepository;
            _studentsRepository = studentsRepository;

            _courseToEdit = courseToEdit;
            _mode = mode;
            TeacherComboBox.ItemsSource = _teachersRepository.GetAllTeachers(TeacherFilter.Empty);
            LoadCourseData();

        }

        private void LoadCourseData()
        {
            NameTextBox.Text = _courseToEdit.Name;
            DurationTextBox.Text = _courseToEdit.Duration.ToString();
            MaxTextBox.Text = _courseToEdit.MaxStudents.ToString();
            DescriptionTextBox.Text = _courseToEdit.Description;
            if (_courseToEdit.Teacher != null)
            {
                TeacherComboBox.SelectedValue = _courseToEdit.Teacher.ID;
            }
            StartDateTextBox.Text = _courseToEdit.StartDate.ToString();
            StartTimeTextBox.Text = _courseToEdit.StartTime.ToString();
            EndTimeTextBox.Text = _courseToEdit.EndTime.ToString();
            foreach (ComboBoxItem item in DayCourse.Items)
            {
                if (item.Content.ToString() == _courseToEdit.Day)
                {
                    DayCourse.SelectedItem = item;
                    break;
                }
            }
        }
        private bool FindErrors()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show($"Вы не ввели название курса!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                NameTextBox.Focus();
                return false;
            }

            if (TeacherComboBox.SelectedItem == null)
            {
                MessageBox.Show("Вы не выбрали учителя!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                TeacherComboBox.Focus();
                return false;
            }

            if (!int.TryParse(DurationTextBox.Text, out int dur) || dur <= 0)
            {
                MessageBox.Show("Неверный ввод длительности курса!\nВведите положительное число", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                DurationTextBox.Clear();
                DurationTextBox.Focus();
                return false;
            }

            if (!int.TryParse(MaxTextBox.Text, out int max) || max <= 0)
            {
                MessageBox.Show("Неверный ввод количества учеников на курс!\nВведите положительное число", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                MaxTextBox.Clear();
                MaxTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(StartDateTextBox.Text))
            {
                var result = MessageBox.Show("Вы не заполнили поле даты начала курса. Хотите использовать сегодняшнюю дату?",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    StartDateTextBox.Text = DateOnly.FromDateTime(DateTime.Now).ToString();
                }
                else
                {
                    StartDateTextBox.Clear();
                    StartDateTextBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(StartDateTextBox.Text))
            {
                if (!DateOnly.TryParse(StartDateTextBox.Text, out DateOnly date))
                {
                    MessageBox.Show("Неверный формат даты начала!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                    StartDateTextBox.Clear();
                    StartDateTextBox.Focus();
                    return false;
                }
                else
                {
                    if (date < DateOnly.FromDateTime(DateTime.Now) && _mode == "add")
                    {
                        var result = MessageBox.Show("Дата начала не может быть раньше даты создания. Хотите использовать сегодняшнюю дату?",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            StartDateTextBox.Text = DateOnly.FromDateTime(DateTime.Now).ToString();
                        }
                        else
                        {
                            StartDateTextBox.Clear();
                            StartDateTextBox.Focus();
                            return false;
                        }
                    }
                    if (date < _courseToEdit.DateCreate && _mode == "edit")
                    {

                        var result = MessageBox.Show("Дата начала не может быть раньше даты создания. Хотите использовать дату создания как дату начала?",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            StartDateTextBox.Text = _courseToEdit.DateCreate.ToString();
                        }
                        else
                        {
                            StartDateTextBox.Clear();
                            StartDateTextBox.Focus();
                            return false;
                        }
                    }
                }
            }
            if (DayCourse.SelectedItem == null)
            {
                MessageBox.Show("Вы не выбрали день проведения!", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                DayCourse.Focus();
                return false;
            }
            if (!TimeOnly.TryParse(StartTimeTextBox.Text, out TimeOnly start))
            {
                MessageBox.Show("Неверный ввод времени начала!\nВведите в формате чч:мм", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                StartTimeTextBox.Clear();
                StartTimeTextBox.Focus();
                return false;
            }
            if (!TimeOnly.TryParse(EndTimeTextBox.Text, out TimeOnly finish))
            {
                MessageBox.Show("Неверный ввод времени конца!\nВведите в формате чч:мм", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                EndTimeTextBox.Clear();
                EndTimeTextBox.Focus();
                return false;
            }
            if (finish <= start)
            {
                MessageBox.Show("Неверный ввод времени конца!\n", "ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
                EndTimeTextBox.Clear();
                EndTimeTextBox.Focus();
                return false;
            }
            return true;
        }
        private void SaveCourse_Click(object sender, RoutedEventArgs e)
        {
            switch (_mode)
            {
                case "add":
                    try
                    {
                        if (!FindErrors()) return;

                        int selectedTeacherId = (int)TeacherComboBox.SelectedValue;
                        Teacher selectedTeacher = _teachersRepository.GetByID(selectedTeacherId);
                        string selectedDay = ((ComboBoxItem)DayCourse.SelectedItem).Content.ToString();
                        Course course = new Course
                        (
                            NameTextBox.Text,
                            selectedTeacher,
                            DateOnly.Parse(StartDateTextBox.Text),
                            int.Parse(DurationTextBox.Text),
                            selectedDay,
                            TimeOnly.Parse(StartTimeTextBox.Text),
                            TimeOnly.Parse(EndTimeTextBox.Text),
                            int.Parse(MaxTextBox.Text),
                            DescriptionTextBox.Text
                        );

                        _coursesRepository.AddNewCourse(course);
                        selectedTeacher.Courses.Add(course);
                        MessageBox.Show($"Курс {course.Name} успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при создании курса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
                case "edit":
                    try
                    {
                        if (!FindErrors()) return;

                        int selectedTeacherId = (int)TeacherComboBox.SelectedValue;

                        Teacher selectedTeacher = _teachersRepository.GetByID(selectedTeacherId);
                        if (selectedTeacher == null)
                        {
                            MessageBox.Show("Не удалось получить выбранного преподавателя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        Teacher oldTeacher = _courseToEdit.Teacher;

                        if (oldTeacher != null && oldTeacher.ID != selectedTeacher.ID)
                        {
                            oldTeacher.Courses.Remove(_courseToEdit);
                            selectedTeacher.Courses.Add(_courseToEdit);
                        }
                        string selectedDay = ((ComboBoxItem)DayCourse.SelectedItem).Content.ToString();
                        _courseToEdit.Name = NameTextBox.Text;
                        _courseToEdit.Teacher = selectedTeacher;
                        _courseToEdit.StartDate = DateOnly.Parse(StartDateTextBox.Text);
                        _courseToEdit.Duration = int.Parse(DurationTextBox.Text);
                        _courseToEdit.Day = selectedDay;
                        _courseToEdit.StartTime = TimeOnly.Parse(StartTimeTextBox.Text);
                        _courseToEdit.EndTime = TimeOnly.Parse(EndTimeTextBox.Text);
                        _courseToEdit.MaxStudents = int.Parse(MaxTextBox.Text);
                        _courseToEdit.Description = DescriptionTextBox.Text;

                        if (_coursesRepository.Update(_courseToEdit))
                        {
                            MessageBox.Show($"Курс {_courseToEdit.Name} успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при обновлении курса!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при редактировании курса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
            }
        }

        private void CancelAddOrEditCourse_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void AddStudentsButton_Click(object sender, RoutedEventArgs e)
        { 
            ListStudentsForAddToCourseWindow listStudentsForAddToCourse = new ListStudentsForAddToCourseWindow(_coursesRepository, _studentsRepository);
            listStudentsForAddToCourse.ShowDialog();
        }
    }
}
