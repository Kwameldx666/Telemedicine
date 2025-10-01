using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using Telemedicine.Views;
using Telemedicine.Views.Auth;


namespace Telemedicine.ViewModels
{
    public partial class WelcomeViewModel
    {
        [RelayCommand]
        private async Task GoToSignUp()
        {
            // Переход на страницу регистрации
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }

        [RelayCommand]
        private async Task GoToLogin()
        {
            // Переход на страницу входа
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        [RelayCommand]
        private void Urgent()
        {
            // TODO: Реализовать логику для срочного вызова
            Debug.WriteLine("Urgent button was pressed!");
            App.Current.MainPage.DisplayAlert("Urgent", "Urgent call feature not implemented yet.", "OK");
        }
    }
}