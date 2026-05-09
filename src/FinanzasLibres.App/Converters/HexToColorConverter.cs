using System.Globalization;

namespace FinanzasLibres.App.Converters;

/// <summary>
/// Convierte un string de color hexadecimal a un objeto Color de MAUI.
/// </summary>
public class HexToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string hex && !string.IsNullOrEmpty(hex))
        {
            try
            {
                return Color.FromArgb(hex);
            }
            catch
            {
                return Color.FromArgb("#94A3B8");
            }
        }

        return Color.FromArgb("#94A3B8");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
