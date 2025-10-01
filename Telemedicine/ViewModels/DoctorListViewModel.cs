using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Telemedicine.Core.Helper;
using Telemedicine.Core.Services;
using Telemedicine.Domain.Models;

namespace Telemedicine.ViewModels;

public partial class DoctorListViewModel : BaseTabViewModel
{
    [ObservableProperty] private ObservableCollection<Doctor> doctors = new();
    [ObservableProperty] private bool isLoading = false;

    private readonly DoctorsService _doctorsService;

    public DoctorListViewModel()
    {
        _doctorsService = new DoctorsService();
        SelectedTabIndex = 0;

        // загружаем данные при инициализации
        Task.Run(LoadDoctorsAsync);
    }

    private async Task LoadDoctorsAsync()
    {
        try
        {
            IsLoading = true;
            var token = await ApiHelper.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                var doctorsList = await _doctorsService.GetDoctorsAsync();
                Doctors = new ObservableCollection<Doctor>(doctorsList);
            }
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Failed to load doctors: {ex.Message}");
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
    private async Task SelectDoctorAsync(Doctor doctor)
    {
        if (doctor == null) return;

        // Вариант через Shell с передачей параметра
        var route = $"{nameof(Views.DoctorDetailsPage)}?DoctorId={doctor.DocId}";
        await Shell.Current.GoToAsync(route);
    }
}
