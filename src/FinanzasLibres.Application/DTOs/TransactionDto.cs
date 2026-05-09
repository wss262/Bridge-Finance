using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Application.DTOs;

/// <summary>
/// DTO para transferencia de datos de transacción entre capas.
/// Incluye información de categoría desnormalizada para la UI.
/// </summary>
public class TransactionDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIcon { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#FFFFFF";
    public string Comment { get; set; } = string.Empty;
    public TransactionType Type { get; set; }

    /// <summary>Monto formateado con signo (+ para ingresos, - para gastos).</summary>
    public string FormattedAmount => Type == TransactionType.Ingreso
        ? $"+${Amount:N2}"
        : $"-${Amount:N2}";

    /// <summary>Fecha formateada para la UI.</summary>
    public string FormattedDate => Date.ToString("dd MMM yyyy");
}
