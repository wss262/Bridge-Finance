using System.Globalization;

namespace FinanzasLibres.App.Converters;

/// <summary>
/// Convierte un porcentaje (0–100) a un valor de progreso (0.0–1.0) para ProgressBar.
/// </summary>
public class PercentageToProgressConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is decimal percentage)
        {
            var progress = (double)(percentage / 100m);
            return Math.Min(Math.Max(progress, 0.0), 1.0); // Clamp 0–1
        }

        if (value is double dPercentage)
        {
            return Math.Min(Math.Max(dPercentage / 100.0, 0.0), 1.0);
        }

        return 0.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
