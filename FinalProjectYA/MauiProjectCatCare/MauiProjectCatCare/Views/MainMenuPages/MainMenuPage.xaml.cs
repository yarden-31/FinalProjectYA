using ViewModels;

namespace Views;

public partial class MainMenuPage : ContentPage
{
    public MainMenuPage() : this(new MainMenuViewModel())
    {
    }

    public MainMenuPage(MainMenuViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}