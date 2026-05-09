namespace FinanzasLibres.Domain.Enums;

/// <summary>
/// Categorías de gasto basadas en el método de los 7 días.
/// Todas son consideradas esenciales para el cálculo del IMO.
/// </summary>
public enum CategoryType
{
    /// <summary>Vivienda: renta, hipoteca, servicios, mantenimiento</summary>
    Casa = 0,

    /// <summary>Alimentación: supermercado, restaurantes, delivery</summary>
    Alimentacion = 1,

    /// <summary>Transporte: gasolina, mantenimiento, seguro, transporte público</summary>
    Autos = 2,

    /// <summary>Gastos personales: ropa, salud, entretenimiento, educación</summary>
    Personales = 3
}
