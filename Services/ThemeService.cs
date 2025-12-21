namespace DailyReflection.Services;

/// <summary>
/// Service for managing application theme state with instant updates
/// </summary>
public class ThemeService : IThemeService
{
    private bool _isDarkMode;
    
    /// <summary>
    /// Gets the current theme mode
    /// </summary>
    public bool IsDarkMode
    {
        get => _isDarkMode;
        private set
        {
            if (_isDarkMode != value)
            {
                _isDarkMode = value;
                
                // Save to preferences
                Preferences.Set("AppTheme", value ? "dark" : "light");
                
                // Notify subscribers
                OnThemeChanged?.Invoke();
                
                System.Diagnostics.Debug.WriteLine($"?? Theme changed to: {(value ? "Dark ??" : "Light ??")}");
            }
        }
    }

    /// <summary>
    /// Event fired when theme changes
    /// </summary>
    public event Action? OnThemeChanged;

    /// <summary>
    /// Constructor - loads saved theme on initialization
    /// </summary>
    public ThemeService()
    {
        LoadSavedTheme();
    }

    /// <summary>
    /// Toggle between dark and light mode
    /// </summary>
    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        System.Diagnostics.Debug.WriteLine($"?? Theme toggled via navbar");
    }

    /// <summary>
    /// Set theme explicitly
    /// </summary>
    public void SetTheme(bool isDarkMode)
    {
        IsDarkMode = isDarkMode;
    }

    /// <summary>
    /// Load saved theme preference from storage
    /// </summary>
    public void LoadSavedTheme()
    {
        var savedTheme = Preferences.Get("AppTheme", "light");
        _isDarkMode = savedTheme == "dark";
        System.Diagnostics.Debug.WriteLine($"?? Loaded saved theme: {savedTheme} ({(_isDarkMode ? "Dark" : "Light")})");
    }
}
