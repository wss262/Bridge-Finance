using System.Globalization;

namespace FinanzasLibres.App.Converters;

/// <summary>
/// Convierte el nombre de icono de categoría al carácter Unicode correspondiente.
/// </summary>
public class CategoryToIconConverter : IValueConverter
{
    private static readonly Dictionary<string, string> IconMap = new()
    {
        { "home", "🏠" },
        { "food", "🍽️" },
        { "car", "🚗" },
        { "person", "👤" },
        { "circle", "⚪" }
    };

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string iconName && IconMap.TryGetValue(iconName.ToLower(), out var icon))
            return icon;

        return "💰";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
