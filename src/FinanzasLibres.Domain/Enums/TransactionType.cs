namespace FinanzasLibres.Domain.Enums;

/// <summary>
/// Tipo de transacción financiera.
/// </summary>
public enum TransactionType
{
    /// <summary>Ingreso de dinero (salario, freelance, etc.)</summary>
    Ingreso = 0,

    /// <summary>Gasto de dinero (renta, comida, etc.)</summary>
    Gasto = 1
}
