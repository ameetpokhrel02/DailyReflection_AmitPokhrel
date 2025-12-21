using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Services;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for Settings page - handles PIN management and preferences
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;

    public SettingsViewModel(IAuthenticationService authService)
    {
        _authService = authService;
    }

    // Change PIN Dialog
    [ObservableProperty]
    private bool _showChangePinDialog;

    [ObservableProperty]
    private string _oldPin = string.Empty;

    [ObservableProperty]
    private string _newPin = string.Empty;

    [ObservableProperty]
    private string _confirmNewPin = string.Empty;

    [ObservableProperty]
    private string _changePinError = string.Empty;

    [ObservableProperty]
    private string _changePinSuccess = string.Empty;

    [ObservableProperty]
    private bool _isChangingPin;

    // Reset Credentials Dialog
    [ObservableProperty]
    private bool _showResetDialog;

    [ObservableProperty]
    private string _confirmationText = string.Empty;

    [ObservableProperty]
    private string _resetError = string.Empty;

    [ObservableProperty]
    private bool _isResetting;

    // Theme Settings
    [ObservableProperty]
    private string _selectedTheme = "light";

    [ObservableProperty]
    private bool _isDarkMode;

    // General Settings
    [ObservableProperty]
    private bool _autoLock;

    [ObservableProperty]
    private string _fontSize = "medium";

    /// <summary>
    /// Open Change PIN dialog
    /// </summary>
    [RelayCommand]
    public void OpenChangePinDialog()
    {
        ShowChangePinDialog = true;
        OldPin = string.Empty;
        NewPin = string.Empty;
        ConfirmNewPin = string.Empty;
        ChangePinError = string.Empty;
        ChangePinSuccess = string.Empty;
    }

    /// <summary>
    /// Cancel PIN change
    /// </summary>
    [RelayCommand]
    public void CancelChangePin()
    {
        ShowChangePinDialog = false;
        OldPin = string.Empty;
        NewPin = string.Empty;
        ConfirmNewPin = string.Empty;
        ChangePinError = string.Empty;
        ChangePinSuccess = string.Empty;
    }

    /// <summary>
    /// Confirm and execute PIN change
    /// </summary>
    [RelayCommand]
    public async Task ConfirmChangePinAsync()
    {
        ChangePinError = string.Empty;
        ChangePinSuccess = string.Empty;

        // Validation
        if (string.IsNullOrWhiteSpace(OldPin) || OldPin.Length != 4)
        {
            ChangePinError = "Current PIN must be 4 digits";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPin) || NewPin.Length != 4)
        {
            ChangePinError = "New PIN must be 4 digits";
            return;
        }

        if (!NewPin.All(char.IsDigit))
        {
            ChangePinError = "PIN must contain only numbers";
            return;
        }

        if (NewPin != ConfirmNewPin)
        {
            ChangePinError = "New PINs do not match";
            return;
        }

        if (OldPin == NewPin)
        {
            ChangePinError = "New PIN must be different from current PIN";
            return;
        }

        IsChangingPin = true;

        try
        {
            bool success = await _authService.ChangePinAsync(OldPin, NewPin);

            if (success)
            {
                ChangePinSuccess = "PIN changed successfully!";
                await Task.Delay(1500);
                ShowChangePinDialog = false;
            }
            else
            {
                ChangePinError = "Failed to change PIN. Please check your current PIN.";
            }
        }
        catch (Exception ex)
        {
            ChangePinError = $"Error: {ex.Message}";
        }
        finally
        {
            IsChangingPin = false;
        }
    }

    /// <summary>
    /// Open Reset Credentials dialog
    /// </summary>
    [RelayCommand]
    public void OpenResetDialog()
    {
        ShowResetDialog = true;
        ConfirmationText = string.Empty;
        ResetError = string.Empty;
    }

    /// <summary>
    /// Cancel credential reset
    /// </summary>
    [RelayCommand]
    public void CancelReset()
    {
        ShowResetDialog = false;
        ConfirmationText = string.Empty;
        ResetError = string.Empty;
    }

    /// <summary>
    /// Confirm and execute credential reset
    /// </summary>
    [RelayCommand]
    public async Task<bool> ConfirmResetAsync()
    {
        if (ConfirmationText != "RESET")
        {
            ResetError = "Please type RESET to confirm";
            return false;
        }

        IsResetting = true;

        try
        {
            bool success = await _authService.DeleteUserCredentialsAsync();

            if (success)
            {
                System.Diagnostics.Debug.WriteLine("?? Credentials reset successfully");
                return true;
            }
            else
            {
                ResetError = "Failed to reset credentials. Please try again.";
                return false;
            }
        }
        catch (Exception ex)
        {
            ResetError = $"Error: {ex.Message}";
            return false;
        }
        finally
        {
            IsResetting = false;
        }
    }

    /// <summary>
    /// Change theme
    /// </summary>
    [RelayCommand]
    public void ChangeTheme(string theme)
    {
        SelectedTheme = theme;
        IsDarkMode = theme == "dark";
        
        // Save preference
        Preferences.Set("AppTheme", theme);
        
        System.Diagnostics.Debug.WriteLine($"?? Theme changed to: {theme}");
    }

    /// <summary>
    /// Load saved preferences
    /// </summary>
    [RelayCommand]
    public void LoadPreferences()
    {
        SelectedTheme = Preferences.Get("AppTheme", "light");
        IsDarkMode = SelectedTheme == "dark";
        AutoLock = Preferences.Get("AutoLock", false);
        FontSize = Preferences.Get("FontSize", "medium");
    }

    /// <summary>
    /// Save preferences
    /// </summary>
    [RelayCommand]
    public void SavePreferences()
    {
        Preferences.Set("AppTheme", SelectedTheme);
        Preferences.Set("AutoLock", AutoLock);
        Preferences.Set("FontSize", FontSize);
        
        System.Diagnostics.Debug.WriteLine("?? Preferences saved");
    }
}
