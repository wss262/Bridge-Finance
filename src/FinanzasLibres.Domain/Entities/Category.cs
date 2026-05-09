using SQLite;
using FinanzasLibres.Domain.Enums;

namespace FinanzasLibres.Domain.Entities;

/// <summary>
/// Categoría de gasto/ingreso basada en el método de los 7 días.
/// </summary>
public class Category
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Nombre visible de la categoría.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Nombre del icono (ej: "home", "food", "car", "person").</summary>
    public string Icon { get; set; } = string.Empty;

    /// <summary>Color hexadecimal para la UI (ej: "#6366F1").</summary>
    public string Color { get; set; } = "#FFFFFF";

    /// <summary>Tipo de categoría del enum.</summary>
    public CategoryType Type { get; set; }

    /// <summary>
    /// Indica si es un gasto esencial para el cálculo del IMO.
    /// Las 4 categorías del método de 7 días son todas esenciales.
    /// </summary>
    public bool IsEssential { get; set; } = true;
}
