using Telemedicine.ViewModels;

namespace Telemedicine.Views;

public partial class DoctorListPage : ContentPage
{
    public DoctorListPage()
    {
        InitializeComponent();
        BindingContext = new DoctorListViewModel();

    }
}