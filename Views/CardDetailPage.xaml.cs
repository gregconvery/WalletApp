using WalletApp.ViewModels;

namespace WalletApp.Views;

public partial class CardDetailPage : ContentPage
{
    public CardDetailPage(CardDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
