using FinanzasLibres.Domain.Entities;

namespace FinanzasLibres.Domain.Interfaces;

/// <summary>
/// Contrato para el repositorio de metas financieras.
/// Opera como singleton: solo hay una configuración de metas por usuario.
/// </summary>
public interface IFinancialGoalRepository
{
    /// <summary>Obtiene la configuración actual de metas (o null si no existe).</summary>
    Task<FinancialGoal?> GetAsync();

    /// <summary>Guarda o actualiza la configuración de metas.</summary>
    Task<int> SaveOrUpdateAsync(FinancialGoal goal);
}
