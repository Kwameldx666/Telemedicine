using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Telemedicine.Core.Helper;
using Telemedicine.Core.Services;
using Telemedicine.Domain.Models;

namespace Telemedicine.ViewModels;

public partial class NotificationViewModel : BaseTabViewModel
{
    private readonly NotificationService _service = new();

    [ObservableProperty] private NotificationRequest? currentRequest;
    [ObservableProperty] private bool isApproved;
    [ObservableProperty] private Color statusIconColor = Color.FromArgb("#FFA500"); // ожидание
    [ObservableProperty] private string statusIcon = "⏳";
    [ObservableProperty] private string statusTitle = "Your Request is Being Processed";
    [ObservableProperty] private string statusDescription = "We are reviewing your request. You will be notified once a decision is made.";
    [ObservableProperty] private bool isLoaded;

    public NotificationViewModel()
    {
        SelectedTabIndex = 1; 
    }

    private NotificationRequest BuildRequest()
    {
        return new NotificationRequest
        {
            Name = "Default Patient",
            Disease = "ochelari", 
            Address = "St. Broxlyn 212",
            Description = "Initial consultation request from mobile app."
        };
    }

    private void UpdateStatusDisplay()
    {
        if (CurrentRequest is null) return;

        IsApproved = CurrentRequest.IsConfirmed;

        if (IsApproved)
        {
            StatusIconColor = Color.FromArgb("#00E676");
            StatusIcon = "✓";
            StatusTitle = "Your Request Has Been Approved";
            StatusDescription = "Your consultation has been approved. You will receive further details shortly.";
        }
        else
        {
            StatusIconColor = Color.FromArgb("#FFA500");
            StatusIcon = "⏳";
            StatusTitle = "Your Request is Being Processed";
            StatusDescription = "We are reviewing your request. You will be notified once a decision is made.";
        }
    }

    [RelayCommand]
    public async Task LoadFromServiceAsync()
    {
        if (IsLoaded) return;

        string token = await ApiHelper.GetTokenAsync() ?? string.Empty;
        if (string.IsNullOrEmpty(token))
        {
            await ShowAlert("Error", "Authentication token is missing.");
            return;
        }

        var requestToSend = CurrentRequest ?? BuildRequest();
        var result = await _service.AddConsultationAsync(requestToSend);

        if (result is not null)
        {
            CurrentRequest = result;
            UpdateStatusDisplay();
            IsLoaded = true;
        }
        else
        {
            await ShowAlert("Error", "Failed to send or retrieve consultation request.");
        }
    }

    [RelayCommand]
    private async Task ConfirmRequestAsync()
    {
        if (CurrentRequest != null)
        {
            CurrentRequest.IsConfirmed = true;
            UpdateStatusDisplay();
            // TODO: добавить вызов API Confirm, если сервер это поддерживает
            await ShowAlert("Confirmed", "Your request has been confirmed!");
        }
    }

    [RelayCommand]
    private async Task CancelRequestAsync()
    {
        var result = await Application.Current.MainPage.DisplayAlert(
            "Cancel Request",
            "Are you sure you want to cancel this request?",
            "Yes, Cancel",
            "No, Keep");

        if (result)
        {
            // TODO: добавить вызов API Cancel, если сервер это поддерживает
            CurrentRequest = null;
            IsLoaded = false;
            await ShowAlert("Cancelled", "Your request has been cancelled.");
            await GoBackAsync();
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
    private async Task ShowHeaderMenuAsync()
    {
        var result = await Application.Current.MainPage.DisplayActionSheet(
            "Options",
            "Cancel",
            null,
            "Mark as Read",
            "Delete Notification",
            "Settings");

        if (!string.IsNullOrEmpty(result) && result != "Cancel")
        {
            await ShowAlert("Action", $"Selected: {result}");
        }
    }
}
