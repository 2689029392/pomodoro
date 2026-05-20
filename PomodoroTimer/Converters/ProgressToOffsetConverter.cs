using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace PomodoroTimer.Converters;

public class ProgressToOffsetConverter : MarkupExtension, IMultiValueConverter
{
    public override object ProvideValue(IServiceProvider serviceProvider) => this;

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length >= 2 && values[0] is double progress && values[1] is double circumference)
        {
            return circumference * (1.0 - progress);
        }
        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
