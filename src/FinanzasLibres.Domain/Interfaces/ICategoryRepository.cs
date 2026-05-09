using FinanzasLibres.Domain.Entities;

namespace FinanzasLibres.Domain.Interfaces;

/// <summary>
/// Contrato para el repositorio de categorías.
/// </summary>
public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<int> AddAsync(Category category);
    Task<int> UpdateAsync(Category category);

    /// <summary>Obtiene todas las categorías marcadas como esenciales.</summary>
    Task<List<Category>> GetAllEssentialAsync();
}
