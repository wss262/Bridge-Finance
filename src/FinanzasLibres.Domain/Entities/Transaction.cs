using SQLite;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Domain.Entities;

/// <summary>
/// Representa un movimiento financiero (ingreso o gasto).
/// </summary>
public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Monto de la transacción en la moneda local.</summary>
    public decimal Amount { get; set; }

    /// <summary>Fecha en que ocurrió la transacción.</summary>
    public DateTime Date { get; set; }

    /// <summary>ID de la categoría asociada.</summary>
    public int CategoryId { get; set; }

    /// <summary>Comentario opcional descriptivo.</summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>Tipo: Ingreso o Gasto.</summary>
    public TransactionType Type { get; set; }

    /// <summary>Fecha de creación del registro.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
