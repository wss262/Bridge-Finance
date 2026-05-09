using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Application.Validators;

/// <summary>
/// Validador de datos de transacciones financieras.
/// Aplica reglas de negocio antes de persistir los datos.
/// </summary>
public class TransactionValidator
{
    public const int MaxCommentLength = 200;
    public const decimal MaxAmount = 99_999_999.99m;

    /// <summary>
    /// Valida una transacción y devuelve una lista de errores.
    /// Lista vacía = transacción válida.
    /// </summary>
    public List<string> Validate(Transaction transaction)
    {
        var errors = new List<string>();

        // Validar monto
        if (transaction.Amount <= 0)
            errors.Add("El monto debe ser mayor a cero.");

        if (transaction.Amount > MaxAmount)
            errors.Add($"El monto no puede exceder ${MaxAmount:N2}.");

        // Validar fecha (no puede ser futura)
        if (transaction.Date.Date > DateTime.Today)
            errors.Add("La fecha no puede ser futura.");

        // Validar fecha (no puede ser demasiado antigua, máximo 10 años)
        if (transaction.Date.Date < DateTime.Today.AddYears(-10))
            errors.Add("La fecha no puede ser mayor a 10 años en el pasado.");

        // Validar categoría
        if (transaction.CategoryId <= 0)
            errors.Add("Debes seleccionar una categoría válida.");

        // Validar comentario
        if (transaction.Comment?.Length > MaxCommentLength)
            errors.Add($"El comentario no puede exceder {MaxCommentLength} caracteres.");

        // Validar tipo
        if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
            errors.Add("El tipo de transacción no es válido.");

        return errors;
    }

    /// <summary>
    /// Verifica si una transacción es válida.
    /// </summary>
    public bool IsValid(Transaction transaction) => Validate(transaction).Count == 0;
}
