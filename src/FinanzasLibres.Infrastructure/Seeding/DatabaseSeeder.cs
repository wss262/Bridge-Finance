using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using FinanzasLibres.Domain.Interfaces;

namespace FinanzasLibres.Infrastructure.Seeding;

/// <summary>
/// Semilla las categorías por defecto del método de los 7 días.
/// Se ejecuta al iniciar la app si no existen categorías.
/// </summary>
public class DatabaseSeeder
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IFinancialGoalRepository _goalRepository;

    public DatabaseSeeder(
        ICategoryRepository categoryRepository,
        IFinancialGoalRepository goalRepository)
    {
        _categoryRepository = categoryRepository;
        _goalRepository = goalRepository;
    }

    /// <summary>
    /// Ejecuta la siembra de datos iniciales si es necesario.
    /// Es idempotente: solo inserta si no hay datos previos.
    /// </summary>
    public async Task SeedAsync()
    {
        await SeedCategoriesAsync();
        await SeedDefaultGoalsAsync();
    }

    private async Task SeedCategoriesAsync()
    {
        var existing = await _categoryRepository.GetAllAsync();
        if (existing.Count > 0) return;

        var defaultCategories = new List<Category>
        {
            new()
            {
                Name = "Casa",
                Icon = "home",
                Color = "#6366F1",
                Type = CategoryType.Casa,
                IsEssential = true
            },
            new()
            {
                Name = "Alimentación",
                Icon = "food",
                Color = "#F59E0B",
                Type = CategoryType.Alimentacion,
                IsEssential = true
            },
            new()
            {
                Name = "Autos",
                Icon = "car",
                Color = "#10B981",
                Type = CategoryType.Autos,
                IsEssential = true
            },
            new()
            {
                Name = "Personales",
                Icon = "person",
                Color = "#EC4899",
                Type = CategoryType.Personales,
                IsEssential = true
            }
        };

        foreach (var category in defaultCategories)
        {
            await _categoryRepository.AddAsync(category);
        }
    }

    private async Task SeedDefaultGoalsAsync()
    {
        var existing = await _goalRepository.GetAsync();
        if (existing != null) return;

        await _goalRepository.SaveOrUpdateAsync(new FinancialGoal
        {
            MonthlyDesiredHours = 160,
            EmergencyFundMonths = 6,
            IndependentMonthlyIncome = 0
        });
    }
}
