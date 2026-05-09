namespace FinanzasLibres.Domain.Services;

/// <summary>
/// Calculadora financiera con lógica de negocio pura.
/// Implementa las fórmulas del Ingreso Mínimo Operativo (IMO),
/// Valor-Hora, Fondo de Emergencia y Puente de Ingresos.
/// Sin dependencias externas.
/// </summary>
public static class FinancialCalculator
{
    /// <summary>
    /// Factor de seguridad aplicado sobre los gastos esenciales para obtener el IMO.
    /// El 30% adicional cubre imprevistos, impuestos y ahorro mínimo.
    /// </summary>
    public const decimal SafetyFactor = 1.3m;

    /// <summary>
    /// Calcula el Ingreso Mínimo Operativo (IMO).
    /// Fórmula: Σ(gastos esenciales mensuales) × 1.3
    /// </summary>
    /// <param name="totalEssentialExpenses">Suma de gastos esenciales del mes.</param>
    /// <returns>El IMO mensual requerido.</returns>
    /// <exception cref="ArgumentException">Si los gastos son negativos.</exception>
    public static decimal CalculateIMO(decimal totalEssentialExpenses)
    {
        if (totalEssentialExpenses < 0)
            throw new ArgumentException(
                "Los gastos esenciales no pueden ser negativos.",
                nameof(totalEssentialExpenses));

        return totalEssentialExpenses * SafetyFactor;
    }

    /// <summary>
    /// Calcula el Ingreso Operativo Diario (IOD).
    /// Fórmula: IMO / 30
    /// </summary>
    /// <param name="imo">Ingreso Mínimo Operativo mensual.</param>
    /// <returns>El ingreso diario necesario.</returns>
    public static decimal CalculateIOD(decimal imo)
    {
        if (imo < 0)
            throw new ArgumentException(
                "El IMO no puede ser negativo.", nameof(imo));

        return Math.Round(imo / 30m, 2);
    }

    /// <summary>
    /// Calcula el Valor-Hora que deberías cobrar.
    /// Fórmula: IOD / (horas mensuales deseadas / 30)
    /// Equivalente a: IMO / horas mensuales deseadas
    /// </summary>
    /// <param name="imo">Ingreso Mínimo Operativo mensual.</param>
    /// <param name="monthlyDesiredHours">Horas mensuales que deseas trabajar.</param>
    /// <returns>El valor por hora que debes cobrar.</returns>
    /// <exception cref="ArgumentException">Si las horas son <= 0.</exception>
    public static decimal CalculateHourlyRate(decimal imo, int monthlyDesiredHours)
    {
        if (monthlyDesiredHours <= 0)
            throw new ArgumentException(
                "Las horas mensuales deben ser mayores a cero.",
                nameof(monthlyDesiredHours));

        if (imo < 0)
            throw new ArgumentException(
                "El IMO no puede ser negativo.", nameof(imo));

        return Math.Round(imo / monthlyDesiredHours, 2);
    }

    /// <summary>
    /// Calcula el rango del Fondo de Emergencia.
    /// Fórmula: IMO × meses (entre 3 y 12)
    /// </summary>
    /// <param name="imo">Ingreso Mínimo Operativo mensual.</param>
    /// <param name="months">Número de meses objetivo (3–12).</param>
    /// <returns>El monto total necesario para el fondo de emergencia.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si los meses están fuera de 3–12.</exception>
    public static decimal CalculateEmergencyFund(decimal imo, int months)
    {
        if (months < 3 || months > 12)
            throw new ArgumentOutOfRangeException(
                nameof(months),
                "Los meses deben estar entre 3 y 12.");

        if (imo < 0)
            throw new ArgumentException(
                "El IMO no puede ser negativo.", nameof(imo));

        return imo * months;
    }

    /// <summary>
    /// Calcula el rango mínimo y máximo del Fondo de Emergencia.
    /// </summary>
    /// <param name="imo">Ingreso Mínimo Operativo mensual.</param>
    /// <returns>Tupla con (mínimo 3 meses, máximo 12 meses).</returns>
    public static (decimal Min, decimal Max) CalculateEmergencyFundRange(decimal imo)
    {
        return (imo * 3, imo * 12);
    }

    /// <summary>
    /// Calcula el porcentaje del Puente de Ingresos.
    /// Muestra qué porcentaje del IMO ya cubres con ingresos independientes.
    /// Fórmula: (ingreso independiente / IMO) × 100
    /// </summary>
    /// <param name="independentIncome">Ingreso mensual independiente actual.</param>
    /// <param name="imo">Ingreso Mínimo Operativo.</param>
    /// <returns>Porcentaje de cobertura (0–100+). Puede superar 100%.</returns>
    public static decimal CalculateIncomeBridge(decimal independentIncome, decimal imo)
    {
        if (imo <= 0)
            return 0;

        if (independentIncome < 0)
            throw new ArgumentException(
                "El ingreso independiente no puede ser negativo.",
                nameof(independentIncome));

        return Math.Round((independentIncome / imo) * 100m, 1);
    }

    /// <summary>
    /// Calcula el porcentaje que representa un monto respecto al total.
    /// Útil para gráficos de distribución de gastos por categoría.
    /// </summary>
    /// <param name="amount">Monto de la categoría.</param>
    /// <param name="total">Total general.</param>
    /// <returns>Porcentaje (0–100).</returns>
    public static decimal CalculatePercentage(decimal amount, decimal total)
    {
        if (total <= 0)
            return 0;

        return Math.Round((amount / total) * 100m, 1);
    }
}
