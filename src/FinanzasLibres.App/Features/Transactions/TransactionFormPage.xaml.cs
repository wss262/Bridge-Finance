namespace FinanzasLibres.App.Features.Transactions;

public partial class TransactionFormPage : ContentPage
{
    private readonly TransactionFormViewModel _viewModel;

    public TransactionFormPage(TransactionFormViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCategoriesCommand.ExecuteAsync(null);
    }
}
