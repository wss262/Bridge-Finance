using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Application.Interfaces;

/// <summary>
/// Contrato para el servicio de transacciones.
/// Orquesta operaciones CRUD con validación y mapeo a DTOs.
/// </summary>
public interface ITransactionService
{
    Task<List<TransactionDto>> GetAllAsync();
    Task<TransactionDto?> GetByIdAsync(int id);
    Task<(bool Success, List<string> Errors)> AddAsync(Transaction transaction);
    Task<(bool Success, List<string> Errors)> UpdateAsync(Transaction transaction);
    Task<bool> DeleteAsync(int id);
    Task<List<TransactionDto>> GetMonthlyAsync(int year, int month);
    Task<List<TransactionDto>> GetByTypeAsync(TransactionType type);
    Task<List<CategorySummaryDto>> GetMonthlyCategorySummaryAsync(int year, int month);
}
