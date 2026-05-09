using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.App.Features.Transactions;

/// <summary>
/// ViewModel para la lista de transacciones.
/// Soporta filtrado por tipo y navegación al formulario.
/// </summary>
public partial class TransactionListViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;

    public TransactionListViewModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private ObservableCollection<TransactionDto> _transactions = new();

    [ObservableProperty]
    private string _selectedFilter = "Todos";

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _currentMonthLabel = string.Empty;

    [ObservableProperty]
    private string _totalLabel = string.Empty;

    public string[] FilterOptions => new[] { "Todos", "Ingresos", "Gastos" };

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;

            var now = DateTime.Now;
            CurrentMonthLabel = now.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-MX"));

            var allTransactions = await _transactionService.GetMonthlyAsync(now.Year, now.Month);

            var filtered = SelectedFilter switch
            {
                "Ingresos" => allTransactions.Where(t => t.Type == TransactionType.Ingreso).ToList(),
                "Gastos" => allTransactions.Where(t => t.Type == TransactionType.Gasto).ToList(),
                _ => allTransactions
            };

            Transactions = new ObservableCollection<TransactionDto>(filtered);
            IsEmpty = Transactions.Count == 0;

            // Calculate total
            var total = filtered.Sum(t => t.Type == TransactionType.Ingreso ? t.Amount : -t.Amount);
            TotalLabel = total >= 0 ? $"+${total:N2}" : $"-${Math.Abs(total):N2}";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading transactions: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddTransactionAsync()
    {
        await Shell.Current.GoToAsync(nameof(TransactionFormPage));
    }

    [RelayCommand]
    private async Task EditTransactionAsync(TransactionDto transaction)
    {
        if (transaction == null) return;

        await Shell.Current.GoToAsync($"{nameof(TransactionFormPage)}?id={transaction.Id}");
    }

    [RelayCommand]
    private async Task DeleteTransactionAsync(TransactionDto transaction)
    {
        if (transaction == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Eliminar",
            $"¿Eliminar este movimiento de ${transaction.Amount:N2}?",
            "Eliminar",
            "Cancelar");

        if (!confirm) return;

        var result = await _transactionService.DeleteAsync(transaction.Id);
        if (result)
        {
            Transactions.Remove(transaction);
            IsEmpty = Transactions.Count == 0;
        }
    }

    [RelayCommand]
    private async Task FilterChangedAsync(string filter)
    {
        SelectedFilter = filter;
        await LoadDataAsync();
    }
}
