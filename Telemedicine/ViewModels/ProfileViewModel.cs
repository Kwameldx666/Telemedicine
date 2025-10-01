using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Telemedicine.Domain.Models;
using Telemedicine.Views.Auth;


namespace Telemedicine.ViewModels;

public partial class ProfileViewModel : BaseTabViewModel
{
    [ObservableProperty] private UserProfile? currentUser;
    [ObservableProperty] private bool isLoading = false;

    private readonly AuthentificationService _authService;

    public ProfileViewModel()
    {
        SelectedTabIndex = 3; // Profile активна
        _authService = new AuthentificationService();
        Task.Run(LoadUserProfileAsync); // или вызвать в OnAppearing страницы
    }

    private async Task LoadUserProfileAsync()
    {
        try
        {
            IsLoading = true;
            var userInfo = await _authService.GetProfileAsync();

            CurrentUser = new UserProfile
            {
                FullName = userInfo.FullName,
                Email = userInfo.Email,
                Phone = userInfo.Phone,       // исправлено
                Address = userInfo.Address,   // исправлено
                Base64Photo = userInfo.Base64Photo,
                Birthday = userInfo.Birthday,
                Username = userInfo.Username
            };
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Failed to load profile: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task EditProfileAsync()
    {
        await ShowAlert("Edit Profile", "Edit profile functionality will be implemented soon.");
        // В будущем: await Shell.Current.GoToAsync("editprofile");
    }

    [RelayCommand]
    private async Task ShowHeaderMenuAsync()
    {
        var result = await Application.Current.MainPage.DisplayActionSheet(
            "Profile Options",
            "Cancel",
            null,
            "Edit Profile",
            "Settings",
            "Privacy",
            "Help",
            "Logout");

        if (!string.IsNullOrEmpty(result) && result != "Cancel")
        {
            switch (result)
            {
                case "Edit Profile":
                    await EditProfileAsync();
                    break;
                case "Settings":
                    await ShowAlert("Settings", "Settings page will be implemented soon.");
                    break;
                case "Privacy":
                    await ShowAlert("Privacy", "Privacy settings will be implemented soon.");
                    break;
                case "Help":
                    await ShowAlert("Help", "Help page will be implemented soon.");
                    break;
                case "Logout":
                    await LogoutAsync();
                    break;
            }
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        var result = await Application.Current.MainPage.DisplayAlert(
            "Logout",
            "Are you sure you want to logout?",
            "Yes, Logout",
            "Cancel");

        if (result)
        {
            _authService.Logout();
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
    }

    [RelayCommand]
    private async Task ChangeProfilePictureAsync()
    {
        var result = await Application.Current.MainPage.DisplayActionSheet(
            "Change Profile Picture",
            "Cancel",
            null,
            "Take Photo",
            "Choose from Gallery",
            "Remove Picture");

        if (!string.IsNullOrEmpty(result) && result != "Cancel")
        {
            await ShowAlert("Profile Picture", $"Selected: {result}\n\nThis feature will be implemented soon.");
        }
    }
}
