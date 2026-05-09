using SQLite;

namespace FinanzasLibres.Domain.Entities;

/// <summary>
/// Configuración de metas financieras del usuario.
/// Almacena los parámetros necesarios para calcular IMO, Valor-Hora, etc.
/// Se usa como singleton (un solo registro por usuario).
/// </summary>
public class FinancialGoal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Horas mensuales que el usuario desea trabajar como independiente.
    /// Default: 160 horas (equivalente a 8h × 20 días).
    /// </summary>
    public int MonthlyDesiredHours { get; set; } = 160;

    /// <summary>
    /// Número de meses de IMO para el fondo de emergencia (3–12).
    /// Default: 6 meses.
    /// </summary>
    public int EmergencyFundMonths { get; set; } = 6;

    /// <summary>
    /// Ingreso mensual actual proveniente de trabajo independiente/freelance.
    /// Se usa para calcular el Puente de Ingresos (% de cobertura del IMO).
    /// </summary>
    public decimal IndependentMonthlyIncome { get; set; } = 0;

    /// <summary>Fecha de última actualización.</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
