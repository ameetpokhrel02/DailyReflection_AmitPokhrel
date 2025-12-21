using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Services;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for Login page - handles authentication
/// </summary>
public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;

    public LoginViewModel(IAuthenticationService authService)
    {
        _authService = authService;
    }

    [ObservableProperty]
    private string _pin = string.Empty;

    [ObservableProperty]
    private string _confirmPin = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isFirstTime;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _showDefaultPinHint = true;

    /// <summary>
    /// Check if this is first-time setup
    /// </summary>
    [RelayCommand]
    public async Task InitializeAsync()
    {
        try
        {
            if (_authService.IsAuthenticated)
            {
                return;
            }

            await Task.Delay(100);
            IsFirstTime = await _authService.IsFirstTimeSetupAsync();

            if (!IsFirstTime)
            {
                ShowDefaultPinHint = false;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Login init error: {ex.Message}");
            ErrorMessage = "Initializing...";

            await Task.Delay(2000);
            try
            {
                IsFirstTime = await _authService.IsFirstTimeSetupAsync();
                ErrorMessage = string.Empty;
            }
            catch
            {
                ErrorMessage = "Database initialization failed. Please restart the app.";
            }
        }
    }

    /// <summary>
    /// Handle login or PIN setup
    /// </summary>
    [RelayCommand]
    public async Task<bool> SubmitAsync()
    {
        ErrorMessage = string.Empty;
        IsLoading = true;

        try
        {
            // Validation
            if (string.IsNullOrWhiteSpace(Pin) || Pin.Length != 4)
            {
                ErrorMessage = "PIN must be exactly 4 digits";
                return false;
            }

            if (!Pin.All(char.IsDigit))
            {
                ErrorMessage = "PIN must contain only numbers (0-9)";
                return false;
            }

            if (IsFirstTime)
            {
                // First-time setup
                if (string.IsNullOrWhiteSpace(ConfirmPin) || ConfirmPin.Length != 4)
                {
                    ErrorMessage = "Please confirm your PIN";
                    return false;
                }

                if (Pin != ConfirmPin)
                {
                    ErrorMessage = "PINs do not match";
                    return false;
                }

                bool success = await _authService.SetupPinAsync(Pin);
                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("? PIN setup successful");
                    return true;
                }
                else
                {
                    ErrorMessage = "Failed to set up PIN. Please try again.";
                    return false;
                }
            }
            else
            {
                // Existing user login
                bool success = await _authService.ValidatePinAsync(Pin);
                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("? Login successful");
                    return true;
                }
                else
                {
                    ErrorMessage = "Invalid PIN. Please try again.";
                    Pin = string.Empty;
                    return false;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Submit error: {ex.Message}");
            ErrorMessage = $"An error occurred: {ex.Message}";
            return false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Clear form
    /// </summary>
    [RelayCommand]
    public void ClearForm()
    {
        Pin = string.Empty;
        ConfirmPin = string.Empty;
        ErrorMessage = string.Empty;
    }
}
