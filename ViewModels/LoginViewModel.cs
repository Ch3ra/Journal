using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JournalApp.Services;
using JournalApp.Views;

namespace JournalApp.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly SecurityService _securityService;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string pin = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isFirstTime = false;

    [ObservableProperty]
    private string confirmPin = string.Empty;

    [ObservableProperty]
    private string loginButtonText = "Login";

    [ObservableProperty]
    private string welcomeMessage = "Welcome! Please enter your PIN to continue.";

    [ObservableProperty]
    private string pageTitle = "Login";

    [ObservableProperty]
    private string pinLabelText = "Enter PIN:";

    [ObservableProperty]
    private string pinPlaceholder = "Enter your PIN";

    public LoginViewModel(SecurityService securityService)
    {
        _securityService = securityService;
        CheckIfFirstTime();
    }

    private void CheckIfFirstTime()
    {
        IsFirstTime = !_securityService.IsUserSetup();
        if (IsFirstTime)
        {
            LoginButtonText = "Create Account";
            WelcomeMessage = "Welcome! Create your account to get started.\nEnter a PIN to secure your journal.";
            PageTitle = "Register";
            PinLabelText = "Create PIN:";
            PinPlaceholder = "Enter a PIN (min 4 characters)";
        }
        else
        {
            LoginButtonText = "Login";
            WelcomeMessage = "Welcome back! Please enter your PIN to continue.";
            PageTitle = "Login";
            PinLabelText = "Enter PIN:";
            PinPlaceholder = "Enter your PIN";
        }
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Please enter your name";
            return;
        }

        if (string.IsNullOrWhiteSpace(Pin))
        {
            ErrorMessage = "Please enter a PIN";
            return;
        }

        if (IsFirstTime)
        {
            if (string.IsNullOrWhiteSpace(ConfirmPin))
            {
                ErrorMessage = "Please confirm your PIN";
                return;
            }

            if (Pin != ConfirmPin)
            {
                ErrorMessage = "PINs do not match";
                return;
            }

            if (Pin.Length < 4)
            {
                ErrorMessage = "PIN must be at least 4 characters";
                return;
            }

            try
            {
                var (success, errorMsg) = await _securityService.CreateUserAsync(Name, Pin);
                if (!success)
                {
                    ErrorMessage = errorMsg;
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}. Please restart the app.";
                return;
            }

            IsFirstTime = false;
            LoginButtonText = "Login";
            Pin = string.Empty;
            ConfirmPin = string.Empty;
            ErrorMessage = "Account created successfully! Please login with your name and PIN.";
            CheckIfFirstTime(); // Update UI text
            return;
        }

        var isValid = await _securityService.VerifyUserPinAsync(Name, Pin);
        if (!isValid)
        {
            ErrorMessage = "Invalid name or PIN";
            return;
        }

        // Navigate to main page
        await Shell.Current.GoToAsync("//MainPage");
    }
}

