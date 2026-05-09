using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Infrastructure.Data;

namespace FinanzasLibres.Infrastructure.Repositories;

/// <summary>
/// Implementación SQLite del repositorio de metas financieras.
/// Opera como singleton: solo hay una configuración por usuario.
/// </summary>
public class FinancialGoalRepository : IFinancialGoalRepository
{
    private readonly AppDatabase _database;

    public FinancialGoalRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task<FinancialGoal?> GetAsync()
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<FinancialGoal>().FirstOrDefaultAsync();
    }

    public async Task<int> SaveOrUpdateAsync(FinancialGoal goal)
    {
        var db = await _database.GetDatabaseAsync();
        var existing = await db.Table<FinancialGoal>().FirstOrDefaultAsync();

        if (existing != null)
        {
            goal.Id = existing.Id;
            return await db.UpdateAsync(goal);
        }

        return await db.InsertAsync(goal);
    }
}
