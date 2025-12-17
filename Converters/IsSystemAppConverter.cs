using System;
using System.Globalization;
using System.Windows.Data;

namespace ADBConnect.Converters
{
    public class IsSystemAppConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSystemApp)
            {
                return isSystemApp ? "מערכת" : "משתמש";
            }
            return "משתמש";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

