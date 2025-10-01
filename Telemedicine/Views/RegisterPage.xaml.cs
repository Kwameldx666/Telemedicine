using Telemedicine.ViewModels;

namespace Telemedicine.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();

        // —в€зываем View с ViewModel.
        // Ёто единственна€ строка, котора€ нужна в code-behind!
        BindingContext = new RegisterViewModel();
    }
}