using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Telemedicine.Core.Helper;
using Telemedicine.Domain.Models;
using Telemedicine.Views;

namespace Telemedicine.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty] private string email;
        [ObservableProperty] private string password;

        [ObservableProperty] private string emailError;
        [ObservableProperty] private string passwordError;

        private readonly AuthentificationService _apiService;

        public LoginViewModel()
        {
            _apiService = new AuthentificationService();
        }

        public bool Validate()
        {
            bool isValid = true;

            // Email
            if (string.IsNullOrWhiteSpace(Email) ||
                !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                EmailError = "Enter valid email";
                isValid = false;
            }
            else
            {
                EmailError = string.Empty;
            }

            // Password
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 8)
            {
                PasswordError = "Password must be at least 8 characters";
                isValid = false;
            }
            else
            {
                PasswordError = string.Empty;
            }

            return isValid;
        }

        [RelayCommand]
        private async Task Login()
        {
            if (!Validate())
            {
                await App.Current.MainPage.DisplayAlert("Login Failed", "Please check your email and password.", "OK");
                return;
            }

            var loginModel = new LoginModel
            {
                Email = Email,
                Password = Password
            };

            bool success = await _apiService.LoginUserAsync(loginModel);

            Debug.WriteLine($"Attempting login with Email: {Email}");

            if (success)
            {
                string token = await ApiHelper.GetTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    await SecureStorage.SetAsync("auth_token", token);
                    await Shell.Current.GoToAsync(nameof(HomePage));
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Login Failed", "No token received.", "OK");
                }
            }

        }


        [RelayCommand]
        private async Task GoToSignUp()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }
}
