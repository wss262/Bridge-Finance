namespace FinanzasLibres.Application.DTOs;

/// <summary>
/// DTO que resume el gasto total y porcentaje de una categoría.
/// Se usa para alimentar los gráficos circulares del dashboard.
/// </summary>
public class CategorySummaryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIcon { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#FFFFFF";
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }

    /// <summary>Monto formateado para la UI.</summary>
    public string FormattedAmount => $"${TotalAmount:N2}";

    /// <summary>Porcentaje formateado para la UI.</summary>
    public string FormattedPercentage => $"{Percentage:N1}%";
}
