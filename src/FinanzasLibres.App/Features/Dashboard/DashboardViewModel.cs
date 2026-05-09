using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Application.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace FinanzasLibres.App.Features.Dashboard;

/// <summary>
/// ViewModel del Dashboard principal.
/// Muestra el resumen financiero: IMO, Valor-Hora, Puente de Ingresos,
/// distribución de gastos por categoría y fondo de emergencia.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private readonly IFinancialAnalysisService _analysisService;
    private readonly ITransactionService _transactionService;

    public DashboardViewModel(
        IFinancialAnalysisService analysisService,
        ITransactionService transactionService)
    {
        _analysisService = analysisService;
        _transactionService = transactionService;
    }

    // ── Observable Properties ──

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _greeting = string.Empty;

    [ObservableProperty]
    private string _currentMonth = string.Empty;

    // Financial Summary
    [ObservableProperty]
    private string _formattedIMO = "$0.00";

    [ObservableProperty]
    private string _formattedIOD = "$0.00";

    [ObservableProperty]
    private string _formattedHourlyRate = "$0.00";

    [ObservableProperty]
    private int _monthlyDesiredHours;

    [ObservableProperty]
    private string _formattedNetBalance = "$0.00";

    [ObservableProperty]
    private bool _isPositiveBalance;

    // Income Bridge
    [ObservableProperty]
    private string _formattedBridgePercentage = "0%";

    [ObservableProperty]
    private double _bridgeProgress;

    [ObservableProperty]
    private string _bridgeStatus = "Sin datos";

    // Emergency Fund
    [ObservableProperty]
    private string _formattedEmergencyTarget = "$0";

    [ObservableProperty]
    private int _emergencyFundMonths;

    [ObservableProperty]
    private string _formattedEmergencyRange = "$0 – $0";

    // Totals
    [ObservableProperty]
    private string _formattedTotalIncome = "$0.00";

    [ObservableProperty]
    private string _formattedTotalExpenses = "$0.00";

    // Charts
    [ObservableProperty]
    private ISeries[] _expenseSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private ObservableCollection<CategorySummaryDto> _categoryBreakdown = new();

    // ── Commands ──

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;

            // Set greeting
            var hour = DateTime.Now.Hour;
            Greeting = hour switch
            {
                < 12 => "Buenos días ☀️",
                < 18 => "Buenas tardes 🌤️",
                _ => "Buenas noches 🌙"
            };

            var now = DateTime.Now;
            CurrentMonth = now.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-MX"));

            // Load financial summary
            var summary = await _analysisService.GetMonthlySummaryAsync(now.Year, now.Month);

            // Update UI properties
            FormattedIMO = summary.FormattedIMO;
            FormattedIOD = summary.FormattedIOD;
            FormattedHourlyRate = summary.FormattedHourlyRate;
            MonthlyDesiredHours = summary.MonthlyDesiredHours;
            FormattedNetBalance = summary.FormattedNetBalance;
            IsPositiveBalance = summary.NetBalance >= 0;

            FormattedTotalIncome = $"${summary.TotalIncome:N2}";
            FormattedTotalExpenses = $"${summary.TotalExpenses:N2}";

            // Income Bridge
            FormattedBridgePercentage = summary.FormattedBridgePercentage;
            BridgeProgress = Math.Min((double)(summary.IncomeBridgePercentage / 100m), 1.0);
            BridgeStatus = summary.IncomeBridgePercentage switch
            {
                0 => "Aún no has registrado ingresos independientes",
                < 25 => "Inicio del camino 🌱",
                < 50 => "Buen progreso 📈",
                < 75 => "¡Vas muy bien! 🚀",
                < 100 => "¡Casi libre! 🔥",
                _ => "¡Eres libre! 🎉"
            };

            // Emergency Fund
            FormattedEmergencyTarget = summary.FormattedEmergencyTarget;
            EmergencyFundMonths = summary.EmergencyFundMonths;
            FormattedEmergencyRange = $"${summary.EmergencyFundMin:N0} – ${summary.EmergencyFundMax:N0}";

            // Category Breakdown Chart
            CategoryBreakdown = new ObservableCollection<CategorySummaryDto>(summary.CategoryBreakdown);
            UpdateExpenseChart(summary.CategoryBreakdown);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToTransactionsAsync()
    {
        await Shell.Current.GoToAsync("//transactions");
    }

    [RelayCommand]
    private async Task NavigateToGoalsAsync()
    {
        await Shell.Current.GoToAsync("//goals");
    }

    // ── Private Helpers ──

    private void UpdateExpenseChart(List<CategorySummaryDto> categories)
    {
        if (categories.Count == 0)
        {
            ExpenseSeries = new ISeries[]
            {
                new PieSeries<double>
                {
                    Values = new double[] { 1 },
                    Name = "Sin gastos",
                    Fill = new SolidColorPaint(SKColor.Parse("#334155")),
                    Pushout = 0
                }
            };
            return;
        }

        ExpenseSeries = categories.Select(c => new PieSeries<double>
        {
            Values = new double[] { (double)c.TotalAmount },
            Name = c.CategoryName,
            Fill = new SolidColorPaint(SKColor.Parse(c.CategoryColor)),
            Pushout = 3,
            MaxOuterRadius = 0.9,
            InnerRadius = 60
        } as ISeries).ToArray();
    }
}
