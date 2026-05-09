using CommunityToolkit.Maui;
using FinanzasLibres.App.Converters;
using FinanzasLibres.App.Features.Dashboard;
using FinanzasLibres.App.Features.Goals;
using FinanzasLibres.App.Features.Settings;
using FinanzasLibres.App.Features.Transactions;
using FinanzasLibres.Application.Interfaces;
using FinanzasLibres.Application.Services;
using FinanzasLibres.Application.Validators;
using FinanzasLibres.Domain.Interfaces;
using FinanzasLibres.Infrastructure.Data;
using FinanzasLibres.Infrastructure.Repositories;
using FinanzasLibres.Infrastructure.Seeding;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace FinanzasLibres.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                // Se usarán fonts del sistema si Inter no está disponible
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-Bold.ttf", "InterBold");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
            });

        // ── Infrastructure ──
        builder.Services.AddSingleton<AppDatabase>();
        builder.Services.AddSingleton<DatabaseSeeder>();

        // ── Repositories ──
        builder.Services.AddSingleton<ITransactionRepository, TransactionRepository>();
        builder.Services.AddSingleton<ICategoryRepository, CategoryRepository>();
        builder.Services.AddSingleton<IFinancialGoalRepository, FinancialGoalRepository>();

        // ── Application Services ──
        builder.Services.AddSingleton<TransactionValidator>();
        builder.Services.AddSingleton<ITransactionService, TransactionService>();
        builder.Services.AddSingleton<IFinancialAnalysisService, FinancialAnalysisService>();

        // ── ViewModels ──
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<TransactionListViewModel>();
        builder.Services.AddTransient<TransactionFormViewModel>();
        builder.Services.AddTransient<GoalsViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // ── Pages ──
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<TransactionListPage>();
        builder.Services.AddTransient<TransactionFormPage>();
        builder.Services.AddTransient<GoalsPage>();
        builder.Services.AddTransient<SettingsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
