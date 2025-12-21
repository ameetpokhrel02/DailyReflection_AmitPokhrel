using DailyReflection.Data.Models;
using MudBlazor;

namespace DailyReflection.Services;

/// <summary>
/// Interface for theme management service
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets whether dark mode is currently enabled
    /// </summary>
    bool IsDarkMode { get; }

    /// <summary>
    /// Event raised when theme changes
    /// </summary>
    event Action OnThemeChanged;

    /// <summary>
    /// Sets the theme mode
    /// </summary>
    void SetTheme(bool isDark);

    /// <summary>
    /// Toggles between light and dark mode
    /// </summary>
    void ToggleTheme();

    /// <summary>
    /// Gets the current MudBlazor theme
    /// </summary>
    MudTheme GetCurrentTheme();

    /// <summary>
    /// Gets the user's theme preferences from database
    /// </summary>
    Task<UserThemePreferences> GetThemePreferencesAsync();

    /// <summary>
    /// Saves the user's theme preferences to database
    /// </summary>
    Task SaveThemePreferencesAsync(UserThemePreferences preferences);

    /// <summary>
    /// Generates a custom MudBlazor theme from user preferences
    /// </summary>
    MudTheme GenerateCustomTheme(UserThemePreferences preferences);
}
