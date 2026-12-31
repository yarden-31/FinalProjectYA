using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using static Android.Graphics.Paint;

namespace ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {

        // ==========================================
        //                 PROPERTIES
        // ==========================================

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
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

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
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
        //                 COMMANDS
        // ==========================================

        public new ICommand RegisterCommand { get; }
        public new ICommand GoToLoginCommand { get; }
        public new ICommand BackToWelcomeCommand { get; }

        public RegisterViewModel()
        {
            RegisterCommand =
                new Command(async () =>
                {
                    if (string.IsNullOrWhiteSpace(Username) ||
                        string.IsNullOrWhiteSpace(Email) ||
                        string.IsNullOrWhiteSpace(Password))
                    {
                        ErrorMessage = "Please fill out username, email, and password.";
                        return;
                    }

                    if (!Email.Contains("@"))
                    {
                        ErrorMessage = "Please enter a valid email.";
                        return;
                    }

                    if (Password != ConfirmPassword)
                    {
                        ErrorMessage = "Passwords do not match.";
                        return;
                    }

                    ErrorMessage = string.Empty;
                    await Shell.Current.GoToAsync("//MainMenuPage");
                });

            GoToLoginCommand =
                new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));

            BackToWelcomeCommand =
                new Command(async () => await Shell.Current.GoToAsync("//WelcomeMenuPage"));
        }
    }
}