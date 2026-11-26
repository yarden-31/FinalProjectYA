using ViewModels;

namespace Views;

public partial class WelcomeMenuPage : ContentPage
{
    public WelcomeMenuPage() : this(new WelcomeViewModel())
    {

    }

    public WelcomeMenuPage(WelcomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}