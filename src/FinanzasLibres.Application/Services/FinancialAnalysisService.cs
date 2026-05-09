using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Domain.Services;

namespace FinanzasLibres.Application.Services;

/// <summary>
/// Servicio de análisis financiero.
/// Genera resúmenes con todos los indicadores clave para el dashboard.
/// </summary>
public class FinancialAnalysisService : IFinancialAnalysisService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IFinancialGoalRepository _goalRepository;
    private readonly ITransactionService _transactionService;

    public FinancialAnalysisService(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        IFinancialGoalRepository goalRepository,
        ITransactionService transactionService)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _goalRepository = goalRepository;
        _transactionService = transactionService;
    }

    public async Task<FinancialSummaryDto> GetMonthlySummaryAsync(int year, int month)
    {
        // Obtener transacciones del mes
        var transactions = await _transactionRepository.GetMonthlyAsync(year, month);

        // Obtener categorías esenciales
        var essentialCategories = await _categoryRepository.GetAllEssentialAsync();
        var essentialCategoryIds = essentialCategories.Select(c => c.Id).ToHashSet();

        // Obtener metas del usuario
        var goal = await GetGoalsAsync();

        // Calcular totales
        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Ingreso)
            .Sum(t => t.Amount);

        var totalExpenses = transactions
            .Where(t => t.Type == TransactionType.Gasto)
            .Sum(t => t.Amount);

        var totalEssentialExpenses = transactions
            .Where(t => t.Type == TransactionType.Gasto && essentialCategoryIds.Contains(t.CategoryId))
            .Sum(t => t.Amount);

        // Calcular indicadores financieros
        var imo = FinancialCalculator.CalculateIMO(totalEssentialExpenses);
        var iod = FinancialCalculator.CalculateIOD(imo);
        var hourlyRate = FinancialCalculator.CalculateHourlyRate(imo, goal.MonthlyDesiredHours);
        var emergencyFundRange = FinancialCalculator.CalculateEmergencyFundRange(imo);
        var emergencyFundTarget = FinancialCalculator.CalculateEmergencyFund(imo, goal.EmergencyFundMonths);
        var bridgePercentage = FinancialCalculator.CalculateIncomeBridge(
            goal.IndependentMonthlyIncome, imo);

        // Obtener distribución por categoría
        var categoryBreakdown = await _transactionService.GetMonthlyCategorySummaryAsync(year, month);

        return new FinancialSummaryDto
        {
            TotalEssentialExpenses = totalEssentialExpenses,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            IMO = imo,
            IOD = iod,
            HourlyRate = hourlyRate,
            MonthlyDesiredHours = goal.MonthlyDesiredHours,
            EmergencyFundMin = emergencyFundRange.Min,
            EmergencyFundMax = emergencyFundRange.Max,
            EmergencyFundTarget = emergencyFundTarget,
            EmergencyFundMonths = goal.EmergencyFundMonths,
            IndependentMonthlyIncome = goal.IndependentMonthlyIncome,
            IncomeBridgePercentage = bridgePercentage,
            CategoryBreakdown = categoryBreakdown
        };
    }

    public async Task<FinancialGoal> GetGoalsAsync()
    {
        var goal = await _goalRepository.GetAsync();
        return goal ?? new FinancialGoal();
    }

    public async Task SaveGoalsAsync(FinancialGoal goal)
    {
        goal.UpdatedAt = DateTime.UtcNow;
        await _goalRepository.SaveOrUpdateAsync(goal);
    }
}
