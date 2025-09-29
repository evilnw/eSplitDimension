using System.Globalization;
using Avalonia.Data.Converters;

namespace eSplitDimension.Utilities.Converters;

public class NonEmptyStringToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo? culture)
        => !String.IsNullOrEmpty(value as string);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo? culture)
        => throw new NotSupportedException();
}