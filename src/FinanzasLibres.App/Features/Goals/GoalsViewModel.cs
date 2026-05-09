using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Services;

namespace FinanzasLibres.App.Features.Goals;

/// <summary>
/// ViewModel para la configuración de metas financieras.
/// Permite ajustar horas, meses de emergencia e ingreso independiente,
/// recalculando en vivo los indicadores financieros.
/// </summary>
public partial class GoalsViewModel : ObservableObject
{
    private readonly IFinancialAnalysisService _analysisService;

    public GoalsViewModel(IFinancialAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _isSaving;
    [ObservableProperty] private string _saveStatus = string.Empty;

    // Configuration
    [ObservableProperty] private int _monthlyDesiredHours = 160;
    [ObservableProperty] private int _emergencyFundMonths = 6;
    [ObservableProperty] private string _independentIncomeText = "0";

    // Calculated (live)
    [ObservableProperty] private string _formattedIMO = "$0.00";
    [ObservableProperty] private string _formattedHourlyRate = "$0.00";
    [ObservableProperty] private string _formattedEmergencyTarget = "$0";
    [ObservableProperty] private string _formattedBridgePercentage = "0%";
    [ObservableProperty] private string _hoursPerDay = "0h";

    private decimal _currentIMO;

    partial void OnMonthlyDesiredHoursChanged(int value) => Recalculate();
    partial void OnEmergencyFundMonthsChanged(int value) => Recalculate();
    partial void OnIndependentIncomeTextChanged(string value) => Recalculate();

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;
            var goal = await _analysisService.GetGoalsAsync();
            MonthlyDesiredHours = goal.MonthlyDesiredHours;
            EmergencyFundMonths = goal.EmergencyFundMonths;
            IndependentIncomeText = goal.IndependentMonthlyIncome.ToString("F2");

            var now = DateTime.Now;
            var summary = await _analysisService.GetMonthlySummaryAsync(now.Year, now.Month);
            _currentIMO = summary.IMO;
            FormattedIMO = summary.FormattedIMO;
            Recalculate();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading goals: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsSaving) return;
        try
        {
            IsSaving = true;
            decimal.TryParse(IndependentIncomeText, out var income);

            var goal = new FinancialGoal
            {
                MonthlyDesiredHours = MonthlyDesiredHours,
                EmergencyFundMonths = EmergencyFundMonths,
                IndependentMonthlyIncome = income
            };

            await _analysisService.SaveGoalsAsync(goal);
            SaveStatus = "✅ Guardado";
            await Task.Delay(2000);
            SaveStatus = string.Empty;
        }
        catch (Exception ex)
        {
            SaveStatus = $"Error: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private void Recalculate()
    {
        try
        {
            if (_currentIMO <= 0) return;

            var hours = Math.Max(MonthlyDesiredHours, 1);
            var hourlyRate = FinancialCalculator.CalculateHourlyRate(_currentIMO, hours);
            FormattedHourlyRate = $"${hourlyRate:N2}";

            var hoursDay = Math.Round((decimal)hours / 22m, 1);
            HoursPerDay = $"{hoursDay}h/día";

            var months = Math.Clamp(EmergencyFundMonths, 3, 12);
            var emergencyFund = FinancialCalculator.CalculateEmergencyFund(_currentIMO, months);
            FormattedEmergencyTarget = $"${emergencyFund:N0}";

            decimal.TryParse(IndependentIncomeText, out var income);
            var bridge = FinancialCalculator.CalculateIncomeBridge(income, _currentIMO);
            FormattedBridgePercentage = $"{bridge:N1}%";
        }
        catch { /* Ignore calculation errors during input */ }
    }
}
