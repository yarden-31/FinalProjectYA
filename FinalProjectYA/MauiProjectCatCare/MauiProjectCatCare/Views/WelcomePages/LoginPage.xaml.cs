using ViewModels;

namespace Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() : this(new LoginViewModel())
    {
        
    }

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}