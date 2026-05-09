using FinanzasLibres.Domain.Services;
using Xunit;

namespace FinanzasLibres.Domain.Tests;

/// <summary>
/// Tests para la calculadora financiera.
/// Valida las fórmulas de IMO, IOD, Valor-Hora, Fondo de Emergencia y Puente de Ingresos.
/// </summary>
public class FinancialCalculatorTests
{
    // ═══ IMO ═══

    [Fact]
    public void CalculateIMO_WithValidExpenses_ReturnsCorrectIMO()
    {
        // Arrange: gastos esenciales de $20,000
        var expenses = 20_000m;

        // Act
        var imo = FinancialCalculator.CalculateIMO(expenses);

        // Assert: $20,000 × 1.3 = $26,000
        Assert.Equal(26_000m, imo);
    }

    [Fact]
    public void CalculateIMO_WithZeroExpenses_ReturnsZero()
    {
        Assert.Equal(0m, FinancialCalculator.CalculateIMO(0));
    }

    [Fact]
    public void CalculateIMO_WithNegativeExpenses_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => FinancialCalculator.CalculateIMO(-1000m));
    }

    // ═══ IOD ═══

    [Fact]
    public void CalculateIOD_WithValidIMO_ReturnsCorrectIOD()
    {
        var imo = 26_000m;
        var iod = FinancialCalculator.CalculateIOD(imo);

        // $26,000 / 30 = $866.67
        Assert.Equal(866.67m, iod);
    }

    [Fact]
    public void CalculateIOD_WithZeroIMO_ReturnsZero()
    {
        Assert.Equal(0m, FinancialCalculator.CalculateIOD(0));
    }

    // ═══ Valor-Hora ═══

    [Fact]
    public void CalculateHourlyRate_WithValidInputs_ReturnsCorrectRate()
    {
        var imo = 26_000m;
        var hours = 160;

        var rate = FinancialCalculator.CalculateHourlyRate(imo, hours);

        // $26,000 / 160 = $162.50
        Assert.Equal(162.50m, rate);
    }

    [Fact]
    public void CalculateHourlyRate_WithZeroHours_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            FinancialCalculator.CalculateHourlyRate(26_000m, 0));
    }

    [Fact]
    public void CalculateHourlyRate_WithNegativeHours_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            FinancialCalculator.CalculateHourlyRate(26_000m, -10));
    }

    [Fact]
    public void CalculateHourlyRate_WithLessHours_IncreaseRate()
    {
        var imo = 26_000m;

        var rate160 = FinancialCalculator.CalculateHourlyRate(imo, 160);
        var rate120 = FinancialCalculator.CalculateHourlyRate(imo, 120);

        // Fewer hours = higher hourly rate
        Assert.True(rate120 > rate160);
    }

    // ═══ Emergency Fund ═══

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(12)]
    public void CalculateEmergencyFund_WithValidMonths_ReturnsCorrectFund(int months)
    {
        var imo = 26_000m;
        var fund = FinancialCalculator.CalculateEmergencyFund(imo, months);
        Assert.Equal(imo * months, fund);
    }

    [Fact]
    public void CalculateEmergencyFund_WithInvalidMonths_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FinancialCalculator.CalculateEmergencyFund(26_000m, 2));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FinancialCalculator.CalculateEmergencyFund(26_000m, 13));
    }

    [Fact]
    public void CalculateEmergencyFundRange_ReturnsMinAndMax()
    {
        var imo = 26_000m;
        var (min, max) = FinancialCalculator.CalculateEmergencyFundRange(imo);

        Assert.Equal(78_000m, min);   // 3 × $26,000
        Assert.Equal(312_000m, max);  // 12 × $26,000
    }

    // ═══ Income Bridge ═══

    [Fact]
    public void CalculateIncomeBridge_WithZeroIncome_ReturnsZero()
    {
        var bridge = FinancialCalculator.CalculateIncomeBridge(0, 26_000m);
        Assert.Equal(0m, bridge);
    }

    [Fact]
    public void CalculateIncomeBridge_With50Percent_Returns50()
    {
        var bridge = FinancialCalculator.CalculateIncomeBridge(13_000m, 26_000m);
        Assert.Equal(50.0m, bridge);
    }

    [Fact]
    public void CalculateIncomeBridge_With100Percent_Returns100()
    {
        var bridge = FinancialCalculator.CalculateIncomeBridge(26_000m, 26_000m);
        Assert.Equal(100.0m, bridge);
    }

    [Fact]
    public void CalculateIncomeBridge_WithOver100Percent_ReturnsOver100()
    {
        var bridge = FinancialCalculator.CalculateIncomeBridge(52_000m, 26_000m);
        Assert.Equal(200.0m, bridge);
    }

    [Fact]
    public void CalculateIncomeBridge_WithZeroIMO_ReturnsZero()
    {
        var bridge = FinancialCalculator.CalculateIncomeBridge(10_000m, 0);
        Assert.Equal(0m, bridge);
    }

    // ═══ Percentage ═══

    [Fact]
    public void CalculatePercentage_WithValidInputs_ReturnsCorrectPercentage()
    {
        var percentage = FinancialCalculator.CalculatePercentage(5_000m, 20_000m);
        Assert.Equal(25.0m, percentage);
    }

    [Fact]
    public void CalculatePercentage_WithZeroTotal_ReturnsZero()
    {
        Assert.Equal(0m, FinancialCalculator.CalculatePercentage(5_000m, 0));
    }

    // ═══ Integration: Full Financial Scenario ═══

    [Fact]
    public void FullScenario_IndependenceCalculation()
    {
        // Scenario: Monthly essential expenses
        // Casa: $8,000, Alimentación: $5,000, Autos: $3,000, Personales: $4,000
        var totalEssential = 8_000m + 5_000m + 3_000m + 4_000m; // $20,000

        var imo = FinancialCalculator.CalculateIMO(totalEssential);
        Assert.Equal(26_000m, imo);

        var iod = FinancialCalculator.CalculateIOD(imo);
        Assert.Equal(866.67m, iod);

        var hourlyRate = FinancialCalculator.CalculateHourlyRate(imo, 160);
        Assert.Equal(162.50m, hourlyRate);

        var (fundMin, fundMax) = FinancialCalculator.CalculateEmergencyFundRange(imo);
        Assert.Equal(78_000m, fundMin);
        Assert.Equal(312_000m, fundMax);

        // Currently earning $15,000 independently
        var bridge = FinancialCalculator.CalculateIncomeBridge(15_000m, imo);
        Assert.Equal(57.7m, bridge); // ~57.7% coverage
    }
}
