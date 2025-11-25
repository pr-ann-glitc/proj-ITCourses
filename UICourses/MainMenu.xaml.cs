using Data.InMemory;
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
        private readonly ICoursesRepository _coursesRepository;
        private readonly ITeachersRepository _teachersRepository;
        private readonly StatisticService _statisticService;
        public MainMenu()
        {
            InitializeComponent();
            _teachersRepository = new InMemoryTeachers();
            _coursesRepository = new InMemoryCourses(_teachersRepository);
            _statisticService = new StatisticService(_coursesRepository, _teachersRepository);
        }

        private void OpenListCoursesButton_Click(object sender, RoutedEventArgs e)
        {
            ListCoursesWindow listCoursesWindow = new ListCoursesWindow(_coursesRepository, _teachersRepository);
            listCoursesWindow.Show();
            this.Hide();
        }

        private void OpenListTeachersButton_Click(object sender, RoutedEventArgs e)
        {
            ListTeachersWindow listTeachersWindow = new ListTeachersWindow(_teachersRepository);
            listTeachersWindow.Show();
            this.Hide();
        }

        private void OpenListStudentsButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void OpenStatisticWindowButton_Click(object sender, RoutedEventArgs e)
        {
            StatisticsWindow statisticsWindow = new StatisticsWindow(_statisticService);
            statisticsWindow.Show();
            this.Hide();
        }
    }
}
