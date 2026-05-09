using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanzasLibres.App.Features.Settings;

/// <summary>
/// ViewModel para la pantalla de ajustes.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private string _appVersion = "1.0.0";

    [ObservableProperty]
    private string _buildInfo = ".NET MAUI • Clean Architecture • MVVM";

    [RelayCommand]
    private async Task ExportDataAsync()
    {
        await Shell.Current.DisplayAlert(
            "Exportar datos",
            "Esta función estará disponible en una próxima versión.",
            "OK");
    }

    [RelayCommand]
    private async Task ShowAboutAsync()
    {
        await Shell.Current.DisplayAlert(
            "FinanzasLibres",
            "Tu herramienta de gestión financiera personal.\n\n" +
            "Diseñada para ayudarte a transicionar de empleado a emprendedor independiente.\n\n" +
            "Construida con C# .NET MAUI, Clean Architecture y principios SOLID.\n\n" +
            "v1.0.0",
            "Cerrar");
    }

    [RelayCommand]
    private async Task ResetDataAsync()
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "⚠️ Eliminar todos los datos",
            "Esta acción eliminará permanentemente todas tus transacciones y configuración. ¿Estás seguro?",
            "Eliminar todo",
            "Cancelar");

        if (confirm)
        {
            try
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "finanzas.db3");
                if (File.Exists(dbPath))
                    File.Delete(dbPath);

                await Shell.Current.DisplayAlert(
                    "Datos eliminados",
                    "Reinicia la aplicación para comenzar de nuevo.",
                    "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
