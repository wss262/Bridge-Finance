using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Domain.Interfaces;

/// <summary>
/// Contrato para el repositorio de transacciones financieras.
/// </summary>
public interface ITransactionRepository
{
    Task<List<Transaction>> GetAllAsync();
    Task<Transaction?> GetByIdAsync(int id);
    Task<int> AddAsync(Transaction transaction);
    Task<int> UpdateAsync(Transaction transaction);
    Task<int> DeleteAsync(int id);

    /// <summary>Obtiene transacciones en un rango de fechas.</summary>
    Task<List<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>Obtiene transacciones filtradas por categoría.</summary>
    Task<List<Transaction>> GetByCategoryAsync(int categoryId);

    /// <summary>Obtiene transacciones filtradas por tipo (Ingreso/Gasto).</summary>
    Task<List<Transaction>> GetByTypeAsync(TransactionType type);

    /// <summary>Obtiene transacciones del mes y año especificados.</summary>
    Task<List<Transaction>> GetMonthlyAsync(int year, int month);
}
