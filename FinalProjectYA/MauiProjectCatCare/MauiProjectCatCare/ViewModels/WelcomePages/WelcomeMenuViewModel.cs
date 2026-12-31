using System;
using System.Collections.Generic;
using System.Text;
using ViewModels;
using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeMenuViewModel : BaseViewModel
    {
        public new ICommand NavigateToLoginCommand { get; }
        public new ICommand NavigateToRegisterCommand { get; }

        public WelcomeMenuViewModel()
        {
            NavigateToLoginCommand = 
                new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));

            NavigateToRegisterCommand = 
                new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));

        }
    }
}
