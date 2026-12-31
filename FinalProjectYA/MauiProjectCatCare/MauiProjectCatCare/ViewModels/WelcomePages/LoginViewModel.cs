using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        // ==========================================
        //                PROPERTIES
        // ==========================================

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;

        // --------------------------------

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        // --------------------------------

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        // --------------------------------

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        // ==========================================
        //                COMMANDS
        // ==========================================

        public new ICommand LoginCommand { get; }
        public new ICommand GoToRegisterCommand { get; }
        public new ICommand BackToWelcomeCommand { get; }

        public LoginViewModel()
        {
            LoginCommand =
                new Command(async () =>
                {
                    if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                    {
                        ErrorMessage = "Please enter both username and password.";
                        return;
                    }

                    ErrorMessage = string.Empty;
                    await Shell.Current.GoToAsync("//MainMenuPage");
                });

            GoToRegisterCommand =
                new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));

            BackToWelcomeCommand =
                new Command(async () => await Shell.Current.GoToAsync("//WelcomeMenuPage"));
        }
    }
}