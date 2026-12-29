using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        public new ICommand NavigateToWelcomeMenuCommand { get; }

        public WelcomeViewModel()
        {

            NavigateToWelcomeMenuCommand = 
                new Command(async () => await Shell.Current.GoToAsync("//WelcomeMenuPage"));
        }
    }
}
