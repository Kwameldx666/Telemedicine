using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Text.RegularExpressions;
using Telemedicine.Domain.Models;
using Telemedicine.Views.Auth;

namespace Telemedicine.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        [ObservableProperty] private string fullName;
        [ObservableProperty] private string username;
        [ObservableProperty] private string birthday; // строка (yyyy-MM-dd)
        [ObservableProperty] private string email;
        [ObservableProperty] private string phoneNumber;
        [ObservableProperty] private string address;
        [ObservableProperty] private string location;
        [ObservableProperty] private string password;
        [ObservableProperty] private string confirmPassword;
        [ObservableProperty] private ImageSource selectedPhotoSource;

        public string Base64Photo { get; private set; }
        private readonly AuthentificationService _apiService;

        public RegisterViewModel()
        {
            _apiService = new();
        }

        // Ошибки
        [ObservableProperty] private string fullNameError;
        [ObservableProperty] private string usernameError;
        [ObservableProperty] private string birthdayError;
        [ObservableProperty] private string emailError;
        [ObservableProperty] private string phoneError;
        [ObservableProperty] private string addressError;
        [ObservableProperty] private string locationError;
        [ObservableProperty] private string passwordError;
        [ObservableProperty] private string confirmPasswordError;

        public bool Validate()
        {
            bool isValid = true;

            // FullName
            if (string.IsNullOrWhiteSpace(FullName))
            {
                FullNameError = "Full name is required";
                isValid = false;
            }
            else if (FullName.Length < 5 || FullName.Length > 30)
            {
                FullNameError = "Full name must be between 5 and 30 characters";
                isValid = false;
            }
            else FullNameError = string.Empty;

            // Username
            if (string.IsNullOrWhiteSpace(Username))
            {
                UsernameError = "Username is required";
                isValid = false;
            }
            else if (Username.Length < 5 || Username.Length > 30)
            {
                UsernameError = "Username must be between 5 and 30 characters";
                isValid = false;
            }
            else UsernameError = string.Empty;

            // Birthday
            if (string.IsNullOrWhiteSpace(Birthday) ||
                !DateTime.TryParseExact(Birthday, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedBirthday))
            {
                BirthdayError = "Enter valid date (yyyy-MM-dd)";
                isValid = false;
            }
            else if (parsedBirthday > DateTime.Today)
            {
                BirthdayError = "Birthday cannot be in the future";
                isValid = false;
            }
            else BirthdayError = string.Empty;

            // Email
            if (string.IsNullOrWhiteSpace(Email) ||
                !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                EmailError = "Enter valid email";
                isValid = false;
            }
            else if (Email.Length > 30)
            {
                EmailError = "Email cannot be longer than 30 characters";
                isValid = false;
            }
            else EmailError = string.Empty;

            // Phone
            if (string.IsNullOrWhiteSpace(PhoneNumber) ||
                !Regex.IsMatch(PhoneNumber, @"^\+?[0-9]{7,15}$"))
            {
                PhoneError = "Enter valid phone number (7–15 digits, optional +)";
                isValid = false;
            }
            else PhoneError = string.Empty;

            // Address
            if (string.IsNullOrWhiteSpace(Address))
            {
                AddressError = "Address is required";
                isValid = false;
            }
            else if (Address.Length > 30)
            {
                AddressError = "Address cannot be longer than 30 characters";
                isValid = false;
            }
            else AddressError = string.Empty;

            // Location
            if (string.IsNullOrWhiteSpace(Location))
            {
                LocationError = "Location is required";
                isValid = false;
            }
            else LocationError = string.Empty;

            // Password
            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Password is required";
                isValid = false;
            }
            else if (Password.Length < 8 || Password.Length > 50)
            {
                PasswordError = "Password must be between 8 and 50 characters";
                isValid = false;
            }
            else PasswordError = string.Empty;

            // Confirm Password
            if (!string.IsNullOrWhiteSpace(Password) && ConfirmPassword != Password)
            {
                ConfirmPasswordError = "Confirm password does not match";
                isValid = false;
            }
            else ConfirmPasswordError = string.Empty;

            return isValid;
        }

        [RelayCommand]
        private async Task Next()
        {
            if (Validate())
            {
                DateTime.TryParseExact(Birthday, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedBirthday);

                var req = new LoginModel
                {
                    FullName = FullName,
                    Username = Username,
                    Birthday = parsedBirthday.ToString("yyyy-MM-dd"),
                    Email = Email,
                    PhoneNumber = PhoneNumber,
                    Address = Address,
                    Location = Location,
                    Password = Password,
                    Base64Photo = Base64Photo
                };

                bool result = await _apiService.RegisterUserAsync(req);
                if (result)
                {
                    await Application.Current.MainPage.DisplayAlert("Успех", "Зарегистрирован!", "OK");
                    await Shell.Current.GoToAsync(nameof(LoginPage));
                }
                else
                    await Application.Current.MainPage.DisplayAlert("Ошибка", "Ошибка регистрации", "OK");
            }
        }

        [RelayCommand]
        private async Task SelectPhoto()
        {
            var photo = await MediaPicker.PickPhotoAsync();
            if (photo != null)
            {
                using var stream = await photo.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                Base64Photo = Convert.ToBase64String(imageBytes);
                ms.Position = 0;
                SelectedPhotoSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
        }
    }
}
