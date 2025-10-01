using Telemedicine.ViewModels;

namespace Telemedicine.Views.Auth;

public partial class WelcomePage : ContentPage
{
    public WelcomePage()
    {
        InitializeComponent();
        BindingContext = new WelcomeViewModel();
    }
}