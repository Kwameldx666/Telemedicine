using Telemedicine.Views.Auth;
using Telemedicine.Core.Helper; // тут лежит ApiHelper

namespace Telemedicine.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Показываем splash 2.5 секунды
        await Task.Delay(2500);

        // Проверяем токен
        var token = await ApiHelper.GetTokenAsync();

        if (!string.IsNullOrEmpty(token))
        {
            // Пользователь авторизован ? сразу на HomePage
            await Shell.Current.GoToAsync(nameof(HomePage));
        }
        else
        {
            // Не авторизован ? WelcomePage
            await Shell.Current.GoToAsync(nameof(WelcomePage));
        }
    }
}
