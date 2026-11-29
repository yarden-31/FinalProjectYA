using System;
using System.Collections.Generic;
using System.Text;
using ViewModels;
using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeMenuViewModel : BaseViewModel
    {
        public ICommand NavigateToLoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public WelcomeMenuViewModel()
        {
            NavigateToLoginCommand = 
                new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));

            NavigateToRegisterCommand = 
                new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));

        }
    }
}
