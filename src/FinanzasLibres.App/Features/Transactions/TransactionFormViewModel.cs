using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using FinanzasLibres.Domain.Interfaces;

namespace FinanzasLibres.App.Features.Transactions;

[QueryProperty(nameof(TransactionId), "id")]
public partial class TransactionFormViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;
    private readonly ICategoryRepository _categoryRepository;

    public TransactionFormViewModel(
        ITransactionService transactionService,
        ICategoryRepository categoryRepository)
    {
        _transactionService = transactionService;
        _categoryRepository = categoryRepository;
    }

    [ObservableProperty] private int _transactionId;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private string _pageTitle = "Nuevo Movimiento";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _isSaving;
    [ObservableProperty] private string _amountText = string.Empty;
    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private DateTime _maxDate = DateTime.Today;
    [ObservableProperty] private DateTime _minDate = DateTime.Today.AddYears(-10);
    [ObservableProperty] private string _comment = string.Empty;
    [ObservableProperty] private TransactionType _selectedType = TransactionType.Gasto;
    [ObservableProperty] private bool _isExpenseSelected = true;
    [ObservableProperty] private bool _isIncomeSelected;
    [ObservableProperty] private ObservableCollection<Category> _categories = new();
    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private int _commentLength;
    public int MaxCommentLength => 200;

    partial void OnTransactionIdChanged(int value)
    {
        if (value > 0)
        {
            IsEditing = true;
            PageTitle = "Editar Movimiento";
            _ = LoadTransactionAsync(value);
        }
    }

    partial void OnCommentChanged(string value)
    {
        CommentLength = value?.Length ?? 0;
    }

    [RelayCommand]
    private async Task LoadCategoriesAsync()
    {
        var cats = await _categoryRepository.GetAllAsync();
        Categories = new ObservableCollection<Category>(cats);
        if (Categories.Count > 0 && SelectedCategory == null)
            SelectedCategory = Categories[0];
    }

    [RelayCommand]
    private void SelectType(string type)
    {
        if (type == "Ingreso")
        {
            SelectedType = TransactionType.Ingreso;
            IsIncomeSelected = true;
            IsExpenseSelected = false;
        }
        else
        {
            SelectedType = TransactionType.Gasto;
            IsExpenseSelected = true;
            IsIncomeSelected = false;
        }
    }

    [RelayCommand]
    private void SelectCategory(Category category)
    {
        SelectedCategory = category;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsSaving) return;
        try
        {
            IsSaving = true;
            HasError = false;

            if (!decimal.TryParse(AmountText, out var amount) || amount <= 0)
            {
                HasError = true;
                ErrorMessage = "Ingresa un monto válido mayor a cero.";
                return;
            }

            if (SelectedCategory == null)
            {
                HasError = true;
                ErrorMessage = "Selecciona una categoría.";
                return;
            }

            var transaction = new Transaction
            {
                Amount = amount,
                Date = SelectedDate,
                CategoryId = SelectedCategory.Id,
                Comment = Comment?.Trim() ?? string.Empty,
                Type = SelectedType
            };

            if (IsEditing)
            {
                transaction.Id = TransactionId;
                var (success, errors) = await _transactionService.UpdateAsync(transaction);
                if (!success) { HasError = true; ErrorMessage = string.Join("\n", errors); return; }
            }
            else
            {
                var (success, errors) = await _transactionService.AddAsync(transaction);
                if (!success) { HasError = true; ErrorMessage = string.Join("\n", errors); return; }
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex) { HasError = true; ErrorMessage = $"Error: {ex.Message}"; }
        finally { IsSaving = false; }
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");

    private async Task LoadTransactionAsync(int id)
    {
        try
        {
            IsLoading = true;
            var dto = await _transactionService.GetByIdAsync(id);
            if (dto != null)
            {
                AmountText = dto.Amount.ToString("F2");
                SelectedDate = dto.Date;
                Comment = dto.Comment;
                SelectedType = dto.Type;
                IsExpenseSelected = dto.Type == TransactionType.Gasto;
                IsIncomeSelected = dto.Type == TransactionType.Ingreso;
                await LoadCategoriesAsync();
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == dto.CategoryId);
            }
        }
        finally { IsLoading = false; }
    }
}
