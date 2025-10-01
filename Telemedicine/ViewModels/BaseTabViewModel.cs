using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Telemedicine.Views;


namespace Telemedicine.ViewModels;

public abstract partial class BaseTabViewModel : ObservableObject
{
    [ObservableProperty]
    private int selectedTabIndex = 0;

    [ObservableProperty]
    private string homeTabIcon = "home_icon.png";

    [ObservableProperty]
    private string notificationTabIcon = "notification_icon.png";

    [ObservableProperty]
    private string scheduleTabIcon = "schedule_icon.png";

    [ObservableProperty]
    private string profileTabIcon = "user_icon_black.png";

    [ObservableProperty]
    private Color homeTabColor = Colors.Gray;

    [ObservableProperty]
    private Color notificationTabColor = Colors.Gray;

    [ObservableProperty]
    private Color scheduleTabColor = Colors.Gray;

    [ObservableProperty]
    private Color profileTabColor = Colors.Gray;

    [ObservableProperty]
    private FontAttributes homeTabFontAttributes = FontAttributes.None;

    [ObservableProperty]
    private FontAttributes notificationTabFontAttributes = FontAttributes.None;

    [ObservableProperty]
    private FontAttributes scheduleTabFontAttributes = FontAttributes.None;

    [ObservableProperty]
    private FontAttributes profileTabFontAttributes = FontAttributes.None;

    [ObservableProperty]
    private bool hasNotification = true;

    partial void OnSelectedTabIndexChanged(int value)
    {
        UpdateTabState();
    }

    protected virtual void UpdateTabState()
    {
        var activeColor = Color.FromArgb("#00E676");
        var inactiveColor = Colors.Gray;

        // Сбрасываем все состояния
        HomeTabIcon = "home_icon.png";
        NotificationTabIcon = "notification_icon.png";
        ScheduleTabIcon = "schedule_icon.png";
        ProfileTabIcon = "user_icon_black.png";

        HomeTabColor = inactiveColor;
        NotificationTabColor = inactiveColor;
        ScheduleTabColor = inactiveColor;
        ProfileTabColor = inactiveColor;

        HomeTabFontAttributes = FontAttributes.None;
        NotificationTabFontAttributes = FontAttributes.None;
        ScheduleTabFontAttributes = FontAttributes.None;
        ProfileTabFontAttributes = FontAttributes.None;

        // Устанавливаем активную вкладку
        switch (SelectedTabIndex)
        {
            case 0: // Home
                HomeTabIcon = "home_icon_green.png";
                HomeTabColor = activeColor;
                HomeTabFontAttributes = FontAttributes.Bold;
                break;
            case 1: // Notification
                NotificationTabIcon = "notification_icon_green.png";
                NotificationTabColor = activeColor;
                NotificationTabFontAttributes = FontAttributes.Bold;
                break;
            case 2: // Schedule
                ScheduleTabIcon = "schedule_icon_green.png";
                ScheduleTabColor = activeColor;
                ScheduleTabFontAttributes = FontAttributes.Bold;
                break;
            case 3: // Profile
                ProfileTabIcon = "user_icon_green.png";
                ProfileTabColor = activeColor;
                ProfileTabFontAttributes = FontAttributes.Bold;
                break;
        }
    }

    [RelayCommand]
    protected virtual async Task NavigateToHomeAsync()
    {
        SelectedTabIndex = 0;
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync(nameof(HomePage));
        }
    }

    [RelayCommand]
    protected virtual async Task NavigateToNotificationAsync()
    {
        SelectedTabIndex = 1;
        HasNotification = false;
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync(nameof(NotificationPage));
        }
    }

    [RelayCommand]
    protected virtual async Task ShowAddMenuAsync()
    {
        var result = await Application.Current.MainPage.DisplayActionSheet(
            "What would you like to add?",
            "Cancel",
            null,
            "New Appointment",
            "Emergency Contact",
            "Medical Record");

        if (!string.IsNullOrEmpty(result) && result != "Cancel")
        {
            await ShowAlert("Action", $"Selected: {result}");
        }
    }

    [RelayCommand]
    protected virtual async Task NavigateToScheduleAsync()
    {
        SelectedTabIndex = 2;
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync(nameof(HomePage));
        }
    }

    [RelayCommand]
    protected virtual async Task NavigateToProfileAsync()
    {
        SelectedTabIndex = 3;
        await Shell.Current.GoToAsync(nameof(ProfilePage));
    }

    protected static async Task ShowAlert(string title, string message)
    {
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
    }
}