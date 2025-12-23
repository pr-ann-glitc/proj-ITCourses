using Domain;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace UICourses.Converters
{
    public class SubscriptionStatusConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is SubscriptionStatus status)
            {
                return status switch
                {
                    SubscriptionStatus.Yes => "Активна",
                    SubscriptionStatus.No => "Не оплачена",
                    _ => "Не оплачена"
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
