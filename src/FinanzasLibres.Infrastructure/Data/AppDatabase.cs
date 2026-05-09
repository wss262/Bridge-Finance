using SQLite;
using FinanzasLibres.Domain.Entities;

namespace FinanzasLibres.Infrastructure.Data;

/// <summary>
/// Administra la conexión SQLite y la inicialización de tablas.
/// Se registra como Singleton en el contenedor de DI.
/// </summary>
public class AppDatabase
{
    private SQLiteAsyncConnection? _database;
    private bool _initialized;

    /// <summary>
    /// Obtiene la conexión a la base de datos, inicializándola si es necesario.
    /// Usa inicialización lazy para evitar bloquear el hilo principal.
    /// </summary>
    public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_initialized && _database != null)
            return _database;

        _database = new SQLiteAsyncConnection(DatabasePath, DatabaseFlags);
        await InitializeAsync();
        return _database;
    }

    /// <summary>
    /// Ruta al archivo de base de datos en el directorio de datos de la app.
    /// Usa FileSystem.AppDataDirectory para compatibilidad multiplataforma.
    /// </summary>
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, "finanzas.db3");

    /// <summary>
    /// Flags de la conexión SQLite:
    /// - ReadWrite: lectura y escritura
    /// - Create: crea el archivo si no existe
    /// - SharedCache: permite acceso concurrente
    /// </summary>
    private const SQLiteOpenFlags DatabaseFlags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    /// <summary>
    /// Crea las tablas si no existen.
    /// CreateTableAsync es idempotente, no destruye datos existentes.
    /// </summary>
    private async Task InitializeAsync()
    {
        if (_database == null) return;

        await _database.CreateTableAsync<Transaction>();
        await _database.CreateTableAsync<Category>();
        await _database.CreateTableAsync<FinancialGoal>();

        _initialized = true;
    }
}
