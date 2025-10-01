using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Telemedicine.Core.Services;
using Telemedicine.Domain.Models;

namespace Telemedicine.ViewModels;

[QueryProperty(nameof(DoctorId), "DoctorId")]
public partial class DoctorDetailsViewModel : BaseTabViewModel
{
    [ObservableProperty] private Doctor? selectedDoctor;
    [ObservableProperty] private string starsDisplay = string.Empty;
    [ObservableProperty] private ImageSource? selectedPhotoDoctor;

    private readonly DoctorsService _doctorService;
    private readonly NotificationService _notificationService;

    [ObservableProperty]
    private int doctorId;  // Shell сюда передаст ?DoctorId=...

    public DoctorDetailsViewModel()
    {
        _doctorService = new DoctorsService();
        _notificationService = new NotificationService();
    }
    partial void OnDoctorIdChanged(int value)
    {
        if (value > 0)
        {
            _ = LoadDoctorAsync(value); // безопасно для UI
        }
    }

    private async Task LoadDoctorAsync(int doctorId)
    {
        try
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);
            if (doctor != null)
            {
                SelectedDoctor = doctor;

                GenerateStarsDisplay();
            }
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await ShowAlert("Error", $"Failed to load doctor details: {ex.Message}");
            });
        }
    }

    private void GenerateStarsDisplay()
    {
        if (SelectedDoctor == null) return;

        var fullStars = (int)Math.Floor(SelectedDoctor.Stars);
        var hasHalfStar = SelectedDoctor.Stars - fullStars >= 0.5;

        StarsDisplay = new string('⭐', fullStars);
        if (hasHalfStar && fullStars < 5)
        {
            StarsDisplay += "⭐";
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
    private async Task RequestAppointmentAsync()
    {
        if (SelectedDoctor == null) return;

        var req = new NotificationRequest
        {
            Name = $"Consultation with {SelectedDoctor.FullName}",
            Disease = SelectedDoctor.Specs,
            Address = SelectedDoctor.Address,
            Description = $"Request for consultation with {SelectedDoctor.FullName}"
        };

        var response = await _notificationService.AddConsultationAsync(req);

        if (response != null)
        {
            await ShowAlert("Appointment Request",
                $"Your request with Dr. {SelectedDoctor.FullName} has been sent.\nID: {response.ConsId}");
        }
        else
        {
            await ShowAlert("Error", "Failed to send appointment request.");
        }
    }
}
