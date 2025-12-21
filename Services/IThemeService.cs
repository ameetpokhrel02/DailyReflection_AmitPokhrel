namespace DailyReflection.Services;

/// <summary>
/// Interface for managing application theme state
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets the current theme mode (true = dark, false = light)
    /// </summary>
    bool IsDarkMode { get; }

    /// <summary>
    /// Event fired when theme changes
    /// </summary>
    event Action? OnThemeChanged;

    /// <summary>
    /// Toggle between dark and light mode
    /// </summary>
    void ToggleTheme();

    /// <summary>
    /// Set theme explicitly
    /// </summary>
    /// <param name="isDarkMode">True for dark mode, false for light mode</param>
    void SetTheme(bool isDarkMode);

    /// <summary>
    /// Load saved theme preference from storage
    /// </summary>
    void LoadSavedTheme();
}
