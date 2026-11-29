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

    private async void NavigateToLoginCommand(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("LoginCommandPage");
    }

    private async void NavigateToRegisterCommand(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterCommandPage");
    }
}