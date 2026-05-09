using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Application.Validators;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Domain.Services;

namespace FinanzasLibres.Application.Services;

/// <summary>
/// Servicio de aplicación para transacciones financieras.
/// Orquesta validación, mapeo y operaciones CRUD.
/// </summary>
public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly TransactionValidator _validator;

    public TransactionService(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        TransactionValidator validator)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _validator = validator;
    }

    public async Task<List<TransactionDto>> GetAllAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        return await MapToDtosAsync(transactions);
    }

    public async Task<TransactionDto?> GetByIdAsync(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return null;

        var category = await _categoryRepository.GetByIdAsync(transaction.CategoryId);
        return MapToDto(transaction, category);
    }

    public async Task<(bool Success, List<string> Errors)> AddAsync(Transaction transaction)
    {
        var errors = _validator.Validate(transaction);
        if (errors.Count > 0)
            return (false, errors);

        transaction.CreatedAt = DateTime.UtcNow;
        await _transactionRepository.AddAsync(transaction);
        return (true, new List<string>());
    }

    public async Task<(bool Success, List<string> Errors)> UpdateAsync(Transaction transaction)
    {
        var errors = _validator.Validate(transaction);
        if (errors.Count > 0)
            return (false, errors);

        await _transactionRepository.UpdateAsync(transaction);
        return (true, new List<string>());
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _transactionRepository.DeleteAsync(id);
        return result > 0;
    }

    public async Task<List<TransactionDto>> GetMonthlyAsync(int year, int month)
    {
        var transactions = await _transactionRepository.GetMonthlyAsync(year, month);
        return await MapToDtosAsync(transactions);
    }

    public async Task<List<TransactionDto>> GetByTypeAsync(TransactionType type)
    {
        var transactions = await _transactionRepository.GetByTypeAsync(type);
        return await MapToDtosAsync(transactions);
    }

    public async Task<List<CategorySummaryDto>> GetMonthlyCategorySummaryAsync(int year, int month)
    {
        var transactions = await _transactionRepository.GetMonthlyAsync(year, month);
        var categories = await _categoryRepository.GetAllAsync();
        var expenses = transactions.Where(t => t.Type == TransactionType.Gasto).ToList();
        var totalExpenses = expenses.Sum(t => t.Amount);

        var summaries = new List<CategorySummaryDto>();

        foreach (var category in categories)
        {
            var categoryTotal = expenses
                .Where(t => t.CategoryId == category.Id)
                .Sum(t => t.Amount);

            if (categoryTotal > 0)
            {
                summaries.Add(new CategorySummaryDto
                {
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    CategoryIcon = category.Icon,
                    CategoryColor = category.Color,
                    TotalAmount = categoryTotal,
                    Percentage = FinancialCalculator.CalculatePercentage(categoryTotal, totalExpenses)
                });
            }
        }

        return summaries.OrderByDescending(s => s.TotalAmount).ToList();
    }

    // --- Private Helpers ---

    private async Task<List<TransactionDto>> MapToDtosAsync(List<Transaction> transactions)
    {
        var categories = await _categoryRepository.GetAllAsync();
        var categoryMap = categories.ToDictionary(c => c.Id);

        return transactions
            .Select(t => MapToDto(t, categoryMap.GetValueOrDefault(t.CategoryId)))
            .OrderByDescending(t => t.Date)
            .ToList();
    }

    private static TransactionDto MapToDto(Transaction transaction, Category? category)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            CategoryName = category?.Name ?? "Sin categoría",
            CategoryIcon = category?.Icon ?? "circle",
            CategoryColor = category?.Color ?? "#94A3B8",
            Comment = transaction.Comment,
            Type = transaction.Type
        };
    }
}
