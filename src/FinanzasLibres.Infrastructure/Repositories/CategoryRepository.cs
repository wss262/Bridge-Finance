using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Infrastructure.Data;

namespace FinanzasLibres.Infrastructure.Repositories;

/// <summary>
/// Implementación SQLite del repositorio de categorías.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly AppDatabase _database;

    public CategoryRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Category>().ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Category>()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> AddAsync(Category category)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.InsertAsync(category);
    }

    public async Task<int> UpdateAsync(Category category)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.UpdateAsync(category);
    }

    public async Task<List<Category>> GetAllEssentialAsync()
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Category>()
            .Where(c => c.IsEssential)
            .ToListAsync();
    }
}
