using ViewModels;

namespace Views;

public partial class WelcomeMenuPage : ContentPage
{
    public WelcomeMenuPage() : this(new WelcomeMenuViewModel())
    {

    }

    public WelcomeMenuPage(WelcomeMenuViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}