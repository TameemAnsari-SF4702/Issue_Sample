using System.Globalization;

namespace Sample.Converters
{
    /// <summary>
    /// Converts IsSelected boolean to background color.
    /// </summary>
    public class IsSelectedBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSelected)
            {
                return isSelected ? Colors.White : Color.FromArgb("#F5F5F5");
            }
            return Colors.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
