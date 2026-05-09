using System.Globalization;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.App.Converters;

/// <summary>
/// Convierte un monto numérico al color correspondiente:
/// Verde para ingresos (positivo), Rojo para gastos (negativo).
/// </summary>
public class AmountToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is TransactionType type)
        {
            return type == TransactionType.Ingreso
                ? Color.FromArgb("#10B981")  // Success green
                : Color.FromArgb("#EF4444"); // Danger red
        }

        if (value is decimal amount)
        {
            return amount >= 0
                ? Color.FromArgb("#10B981")
                : Color.FromArgb("#EF4444");
        }

        return Color.FromArgb("#F1F5F9"); // Default text
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
