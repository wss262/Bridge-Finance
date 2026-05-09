using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Infrastructure.Data;

namespace FinanzasLibres.Infrastructure.Repositories;

/// <summary>
/// Implementación SQLite del repositorio de transacciones.
/// </summary>
public class TransactionRepository : ITransactionRepository
{
    private readonly AppDatabase _database;

    public TransactionRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task<List<Transaction>> GetAllAsync()
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<int> AddAsync(Transaction transaction)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.InsertAsync(transaction);
    }

    public async Task<int> UpdateAsync(Transaction transaction)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.UpdateAsync(transaction);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.DeleteAsync<Transaction>(id);
    }

    public async Task<List<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetByCategoryAsync(int categoryId)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .Where(t => t.CategoryId == categoryId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetByTypeAsync(TransactionType type)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .Where(t => t.Type == type)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetMonthlyAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var db = await _database.GetDatabaseAsync();
        return await db.Table<Transaction>()
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}
