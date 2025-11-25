using ClassesLibr;
using Data.Interfaces;
using Domain;
using Domain.Statistics;
using ITCourses.Services;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using UICourses.Converters;

namespace UICourses
{
    public partial class StatisticsWindow : Window, INotifyPropertyChanged
    {
        private readonly StatisticService _statisticService;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private PlotModel? _statusPlotModel;
        private PlotModel _teacherPlotModel;
        private List<TeacherStatisticItem> _allTeachersData;
        private Dictionary<int, bool> _selectedTeachers;

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        public PlotModel? StatusPlotModel
        {
            get => _statusPlotModel;
            set
            {
                _statusPlotModel = value;
                OnPropertyChanged();
            }
        }

        public PlotModel TeacherPlotModel
        {
            get => _teacherPlotModel;
            set
            {
                _teacherPlotModel = value;
                OnPropertyChanged();
            }
        }

        public StatisticsWindow(StatisticService statisticService)
        {
            InitializeComponent();
            _statisticService = statisticService;
            DataContext = this;
            LoadTeachers();
            LoadCourseStatistics();
            LoadTeacherStatistics();
        }

        private void LoadTeachers()
        {
            try
            {
                var filter = new TeacherFilter();
                _allTeachersData = _statisticService.GetTeachersCourseStatistics(filter);
                _selectedTeachers = _allTeachersData.ToDictionary(t => t.TeacherID, t => true);
                UpdateTeachersCheckBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка преподавателей: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTeachersCheckBoxes()
        {
            TeachersList.Children.Clear();
            foreach (var teacher in _allTeachersData.OrderBy(t => t.TeacherName))
            {
                var checkBox = new CheckBox
                {
                    Content = teacher.TeacherName,
                    IsChecked = _selectedTeachers[teacher.TeacherID],
                    Margin = new Thickness(2),
                    Tag = teacher.TeacherID 
                };
                checkBox.Checked += TeacherCheckBox_Checked;
                checkBox.Unchecked += TeacherCheckBox_Unchecked;
                TeachersList.Children.Add(checkBox);
            }
        }

        private void TeacherCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.Tag is int teacherId)
            {
                _selectedTeachers[teacherId] = true;
            }
        }

        private void TeacherCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.Tag is int teacherId)
            {
                _selectedTeachers[teacherId] = false;
            }
        }

        
        private void ApplyCourseFilter_Click(object sender, RoutedEventArgs e)
        {
            if (StartDate.HasValue && EndDate.HasValue && StartDate > EndDate)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
             LoadCourseStatistics();
        }

        private void ResetCourseFilter_Click(object sender, RoutedEventArgs e)
        {
            StartDate = null;
            EndDate = null;
            LoadCourseStatistics();
        }

        private void ApplyTeacherFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadTeacherStatistics();
        }

        private void ResetTeacherFilter_Click(object sender, RoutedEventArgs e)
        {
            foreach (var teacherId in _selectedTeachers.Keys.ToList())
            {
                _selectedTeachers[teacherId] = true;
            }
            UpdateTeachersCheckBoxes();
            LoadTeacherStatistics();
        }

        private void SelectAllTeachers_Click(object sender, RoutedEventArgs e)
        {
            foreach (var teacherId in _selectedTeachers.Keys.ToList())
            {
                _selectedTeachers[teacherId] = true;
            }
            UpdateTeachersCheckBoxes();
        }

        private void DeselectAllTeachers_Click(object sender, RoutedEventArgs e)
        {
            foreach (var teacherId in _selectedTeachers.Keys.ToList())
            {
                _selectedTeachers[teacherId] = false;
            }
            UpdateTeachersCheckBoxes();
        }

        private void LoadCourseStatistics()
        {
            try
            {
                var filter = new CourseFilter
                {
                    StartDate = StartDate.HasValue ? DateOnly.FromDateTime(StartDate.Value) : null,
                    EndDate = EndDate.HasValue ? DateOnly.FromDateTime(EndDate.Value) : null
                };

                LoadStatusChart(filter);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке статистики курсов: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTeacherStatistics()
        {
            try
            {
                var selectedTeacherIds = _selectedTeachers
                    .Where(kv => kv.Value)
                    .Select(kv => kv.Key)
                    .ToList();

                var filter = new TeacherFilter
                {
                    SelectedTeachersID = selectedTeacherIds.Any() ? selectedTeacherIds : null
                };

                LoadTeacherChart(filter);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке статистики преподавателей: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private OxyColor GetColorForStatus(CourseStatus status)
        {
            return status switch
            {
                CourseStatus.Created => OxyColor.FromRgb(255, 165, 0), 
                CourseStatus.InProgress => OxyColor.FromRgb(50, 205, 50), 
                CourseStatus.Done => OxyColor.FromRgb(220, 20, 60), 
                _ => OxyColors.Gray 
            };
        }
        private void LoadStatusChart(CourseFilter filter)
        {
            var data = _statisticService.GetCoursesByStatus(filter);
            var plotModel = new PlotModel { Title = "" };
            var pieSeries = new PieSeries
            {
                StrokeThickness = 2.0,
                InsideLabelPosition = 0.5,
                AngleSpan = 360,
                StartAngle = 0
            };
          
            foreach (var item in data)
            {
                var statusName = CourseStatusConverter.ConvertStatus(item.Status);
                var label = $"{statusName}\n{item.Count}";
                var slice = new PieSlice(label, item.Count)
                {
                    IsExploded = false,
                    Fill = GetColorForStatus(item.Status)
                };
                pieSeries.Slices.Add(slice);
            }

            plotModel.Series.Add(pieSeries);
            StatusPlotModel = plotModel;
        }

        private void LoadTeacherChart(TeacherFilter filter)
        {
            var data = _statisticService.GetTeachersCourseStatistics(filter);
            var plotModel = new PlotModel
            {
                Title = "Количество курсов у преподавателей",
                Background = OxyColors.White
            };

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "Преподаватели",
                FontSize = 10,
                Angle = -20
            };

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Количество курсов",
                Minimum = 0,
                FontSize = 12
            };

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(valueAxis);

            var barSeries = new BarSeries
            {
                FillColor = OxyColor.FromRgb(65, 105, 225),
                StrokeColor = OxyColors.Black,
                StrokeThickness = 1,
                LabelPlacement = LabelPlacement.Inside,
                LabelFormatString = "{0}"
            };

            foreach (var item in data)
            {
                barSeries.Items.Add(new BarItem { Value = item.CourseCount });
                categoryAxis.Labels.Add(item.TeacherName);
            }

            plotModel.Series.Add(barSeries);
            TeacherPlotModel = plotModel;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
    }
}