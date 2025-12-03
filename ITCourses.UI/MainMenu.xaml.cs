using Data.Interfaces;
using ITCourses.Services;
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
    /// Логика взаимодействия для MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        private ICoursesRepository coursesRepository = null!;
        private ITeachersRepository teachersRepository = null!;
        private IStudentsRepository studentsRepository = null!;
        private readonly StatisticService _statisticService;
        
        public MainMenu(ICoursesRepository courses, ITeachersRepository teachers, IStudentsRepository students)
        {
            InitializeComponent();
            coursesRepository = courses;
            teachersRepository = teachers;
            studentsRepository = students;
            _statisticService = new StatisticService(coursesRepository, teachersRepository);
        }

        private void OpenListCoursesButton_Click(object sender, RoutedEventArgs e)
        {
            ListCoursesWindow listCoursesWindow = new ListCoursesWindow(coursesRepository, teachersRepository, studentsRepository);
            listCoursesWindow.Show();
            this.Hide();
        }

        private void OpenListTeachersButton_Click(object sender, RoutedEventArgs e)
        {
            ListTeachersWindow listTeachersWindow = new ListTeachersWindow(teachersRepository);
            listTeachersWindow.Show();
            this.Hide();
        }

        private void OpenListStudentsButton_Click(object sender, RoutedEventArgs e)
        {
            ListStudentsWindow listStudentsWindow = new ListStudentsWindow(studentsRepository);
            listStudentsWindow.Show();
            this.Hide();
        }

        private void OpenStatisticWindowButton_Click(object sender, RoutedEventArgs e)
        {
            StatisticsWindow statisticsWindow = new StatisticsWindow(_statisticService);
            statisticsWindow.Show();
            this.Hide();
        }
    }
}
