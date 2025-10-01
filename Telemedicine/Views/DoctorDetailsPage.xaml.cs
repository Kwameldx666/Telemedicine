using Telemedicine.ViewModels;

namespace Telemedicine.Views;

public partial class DoctorDetailsPage : ContentPage
{
    public DoctorDetailsPage()
    {
        InitializeComponent();
        BindingContext = new DoctorDetailsViewModel();
    }


}