using FinanzasLibres.Application.DTOs;
using FinanzasLibres.Domain.Entities;

namespace FinanzasLibres.Application.Interfaces;

/// <summary>
/// Contrato para el servicio de análisis financiero.
/// Genera el resumen completo del dashboard con todos los indicadores.
/// </summary>
public interface IFinancialAnalysisService
{
    /// <summary>
    /// Genera el resumen financiero completo para un mes dado.
    /// Incluye IMO, IOD, Valor-Hora, Fondo de Emergencia y Puente de Ingresos.
    /// </summary>
    Task<FinancialSummaryDto> GetMonthlySummaryAsync(int year, int month);

    /// <summary>
    /// Obtiene la configuración actual de metas financieras.
    /// Si no existe, devuelve valores por defecto.
    /// </summary>
    Task<FinancialGoal> GetGoalsAsync();

    /// <summary>
    /// Actualiza la configuración de metas financieras.
    /// </summary>
    Task SaveGoalsAsync(FinancialGoal goal);
}
