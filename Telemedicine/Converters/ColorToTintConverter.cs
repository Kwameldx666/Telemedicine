using System.Globalization;

namespace Telemedicine.Converters
{
    public class ColorToTintConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                // В .NET MAUI для изменения цвета иконки используется ColorMatrix или TintColor
                return color;
            }
            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
