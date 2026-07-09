using WalletApp.ViewModels;

namespace WalletApp.Views;

public partial class AddCardPage : ContentPage
{
    public AddCardPage(AddCardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
