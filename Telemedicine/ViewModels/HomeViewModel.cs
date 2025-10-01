using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Telemedicine.Core.Services;
using Telemedicine.Domain.Models;

namespace Telemedicine.ViewModels;

public partial class HomeViewModel : BaseTabViewModel
{
    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string disease;
    [ObservableProperty] private string location = string.Empty;
    [ObservableProperty] private string description = string.Empty;

    [ObservableProperty] private bool isUrgent = false;
    [ObservableProperty] private string urgentButtonText = "VERY URGENT";
    [ObservableProperty] private Color urgentButtonColor = Color.FromArgb("#00E676");
    [ObservableProperty] private Color urgentButtonBorderColor = Color.FromArgb("#00E676");

    private readonly NotificationService _notificationService;

    public HomeViewModel()
    {
        SelectedTabIndex = 0; 
        _notificationService = new NotificationService();
    }

    public List<string> DiseaseOptions { get; } = new()
    {
            "ochi", "ochiul", "ochelari","ochii", "vederea", "vedere", "vad",
            "copilul", "copil", "baiatul", "fetita",
            "operatie", "operat", "interventie", "chirurgical", "chirurgicala",
            "picior", "mina", "coloana", "vertebrala", "muschi", "ligamente",
            "fractura", "fracturat", "spinare", "vertebre", "dislocat", "dislocate"
    };

    // Смена состояния кнопки
    partial void OnIsUrgentChanged(bool value)
    {
        if (value)
        {
            UrgentButtonText = "URGENT SELECTED";
            UrgentButtonColor = Color.FromArgb("#FF4444");
            UrgentButtonBorderColor = Color.FromArgb("#FF4444");
        }
        else
        {
            UrgentButtonText = "VERY URGENT";
            UrgentButtonColor = Color.FromArgb("#00E676");
            UrgentButtonBorderColor = Color.FromArgb("#00E676");
        }
    }

    [RelayCommand]
    private async Task RequestAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await ShowAlert("Error", "Please enter your name");
            return;
        }

        if (string.IsNullOrWhiteSpace(Disease))
        {
            await ShowAlert("Error", "Please specify your illness");
            return;
        }

        if (string.IsNullOrWhiteSpace(Location))
        {
            await ShowAlert("Error", "Please enter your location");
            return;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            await ShowAlert("Error", "Please add a short description");
            return;
        }

        try
        {
            var req = new NotificationRequest
            {
                Name = Name,
                Disease = Disease,
                Address = Location,
                Description = IsUrgent ? "[URGENT] " + Description : Description
            };

            var result = await _notificationService.AddConsultationAsync(req);

            if (result != null)
            {
                await ShowAlert("Success",
                    $"Your consultation request has been sent!\n\nRequest ID: {result.ConsId}");
                ClearForm();
            }
            else
            {
                await ShowAlert("Error", "Failed to send your request. Try again later.");
            }
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Unexpected error: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ToggleUrgent()
    {
        IsUrgent = !IsUrgent;
    }

    [RelayCommand]
    private async Task NavigateToDoctorListAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("doctorlist");
        }
    }

    private void ClearForm()
    {
        Name = string.Empty;
        Disease = string.Empty;
        Location = string.Empty;
        Description = string.Empty;
        IsUrgent = false;
    }
}
