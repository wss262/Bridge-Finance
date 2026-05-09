using FinanzasLibres.App.Features.Transactions;

namespace FinanzasLibres.App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registrar rutas para navegación por código
        Routing.RegisterRoute(nameof(TransactionFormPage), typeof(TransactionFormPage));
    }
}
