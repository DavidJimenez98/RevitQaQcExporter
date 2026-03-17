using System;
using System.Globalization;
using System.Windows.Data;
using WpfVisibility = System.Windows.Visibility;

namespace RevitExportDataBatch.Converters
{
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? WpfVisibility.Visible : WpfVisibility.Collapsed;
            }
            return WpfVisibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is WpfVisibility visibility)
            {
                return visibility == WpfVisibility.Visible;
            }
            return false;
        }
    }
}
