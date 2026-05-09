namespace FinanzasLibres.Application.DTOs;

/// <summary>
/// DTO con el resumen financiero completo para el dashboard.
/// Contiene todos los indicadores clave: IMO, IOD, Valor-Hora, Fondo de Emergencia, Puente de Ingresos.
/// </summary>
public class FinancialSummaryDto
{
    /// <summary>Suma de gastos esenciales del mes actual.</summary>
    public decimal TotalEssentialExpenses { get; set; }

    /// <summary>Suma total de ingresos del mes actual.</summary>
    public decimal TotalIncome { get; set; }

    /// <summary>Suma total de gastos del mes actual.</summary>
    public decimal TotalExpenses { get; set; }

    /// <summary>Balance neto del mes (Ingresos - Gastos).</summary>
    public decimal NetBalance => TotalIncome - TotalExpenses;

    /// <summary>Ingreso Mínimo Operativo: gastos esenciales × 1.3</summary>
    public decimal IMO { get; set; }

    /// <summary>Ingreso Operativo Diario: IMO / 30</summary>
    public decimal IOD { get; set; }

    /// <summary>Valor por hora que deberías cobrar: IMO / horas mensuales</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>Horas mensuales configuradas para el cálculo.</summary>
    public int MonthlyDesiredHours { get; set; }

    /// <summary>Fondo de emergencia mínimo (3 meses de IMO).</summary>
    public decimal EmergencyFundMin { get; set; }

    /// <summary>Fondo de emergencia máximo (12 meses de IMO).</summary>
    public decimal EmergencyFundMax { get; set; }

    /// <summary>Fondo de emergencia objetivo (meses configurados × IMO).</summary>
    public decimal EmergencyFundTarget { get; set; }

    /// <summary>Meses configurados para el fondo de emergencia.</summary>
    public int EmergencyFundMonths { get; set; }

    /// <summary>Ingreso independiente mensual actual.</summary>
    public decimal IndependentMonthlyIncome { get; set; }

    /// <summary>Puente de Ingresos: % de cobertura del IMO con ingresos independientes.</summary>
    public decimal IncomeBridgePercentage { get; set; }

    /// <summary>Distribución de gastos por categoría.</summary>
    public List<CategorySummaryDto> CategoryBreakdown { get; set; } = new();

    // Propiedades formateadas para la UI
    public string FormattedIMO => $"${IMO:N2}";
    public string FormattedIOD => $"${IOD:N2}";
    public string FormattedHourlyRate => $"${HourlyRate:N2}";
    public string FormattedNetBalance => NetBalance >= 0
        ? $"+${NetBalance:N2}"
        : $"-${Math.Abs(NetBalance):N2}";
    public string FormattedBridgePercentage => $"{IncomeBridgePercentage:N1}%";
    public string FormattedEmergencyTarget => $"${EmergencyFundTarget:N0}";
}
