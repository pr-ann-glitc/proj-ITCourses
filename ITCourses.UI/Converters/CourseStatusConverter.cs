using Domain;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
namespace UICourses.Converters
{
    public class CourseStatusConverter : IValueConverter
    {
        public static string ConvertStatus(CourseStatus status)
        {
            return status switch
            {
                CourseStatus.Created => "Создан",
                CourseStatus.InProgress => "Активен",
                CourseStatus.Done => "Завершен",
                _ => status.ToString()
            };
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is CourseStatus status)
            {
                return status switch
                {
                    CourseStatus.Created => "Создан",
                    CourseStatus.InProgress => "Активен",
                    CourseStatus.Done => "Завершен",
                    _ => status.ToString()
                };
            }
            return DependencyProperty.UnsetValue;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
