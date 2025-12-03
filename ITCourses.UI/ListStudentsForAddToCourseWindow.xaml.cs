using Domain;
using Data.Interfaces;
using Domain.Statistics;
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
    /// Логика взаимодействия для ListStudentsForAddToCourseWindow.xaml
    /// </summary>
    public partial class ListStudentsForAddToCourseWindow : Window
    {
        private readonly ICoursesRepository _coursesRepository;
        private readonly IStudentsRepository _studentsRepository;
        private Course? _course;
        
        public ListStudentsForAddToCourseWindow(ICoursesRepository coursesRepository, IStudentsRepository studentsRepository)
        {
            _coursesRepository = coursesRepository;
            _studentsRepository = studentsRepository;
        }
    }
}
