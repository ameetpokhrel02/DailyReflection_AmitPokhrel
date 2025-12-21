using DailyReflection.Data;
using DailyReflection.Data.Models;
using Microsoft.EntityFrameworkCore;
using MudBlazor;

namespace DailyReflection.Services;

/// <summary>
/// Service for managing application theme (Light/Dark mode)
/// </summary>
public class ThemeService : IThemeService
{
    private readonly IDbContextFactory<JournalDbContext> _contextFactory;
    private bool _isDarkMode = false;
    private UserThemePreferences? _currentPreferences;

    public event Action? OnThemeChanged;

    public bool IsDarkMode => _isDarkMode;

    public ThemeService(IDbContextFactory<JournalDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        LoadThemePreferences();
    }

    public void SetTheme(bool isDark)
    {
        _isDarkMode = isDark;
        OnThemeChanged?.Invoke();
        System.Diagnostics.Debug.WriteLine($"?? Theme changed to: {(isDark ? "Dark" : "Light")}");
    }

    public void ToggleTheme()
    {
        SetTheme(!_isDarkMode);
    }

    public MudTheme GetCurrentTheme()
    {
        if (_currentPreferences != null && _currentPreferences.PresetTheme == "Custom")
        {
            return GenerateCustomTheme(_currentPreferences);
        }
        
        return GetPresetTheme(_currentPreferences?.PresetTheme ?? "Default");
    }

    public async Task<UserThemePreferences> GetThemePreferencesAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var preferences = await context.ThemePreferences.FirstOrDefaultAsync();
            
            if (preferences == null)
            {
                // Create default preferences
                preferences = new UserThemePreferences();
                context.ThemePreferences.Add(preferences);
                await context.SaveChangesAsync();
            }
            
            _currentPreferences = preferences;
            _isDarkMode = preferences.IsDarkMode;
            
            return preferences;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error loading theme preferences: {ex.Message}");
            return new UserThemePreferences();
        }
    }

    public async Task SaveThemePreferencesAsync(UserThemePreferences preferences)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            
            var existing = await context.ThemePreferences.FirstOrDefaultAsync();
            
            if (existing != null)
            {
                // Update existing
                existing.PrimaryColor = preferences.PrimaryColor;
                existing.SecondaryColor = preferences.SecondaryColor;
                existing.AccentColor = preferences.AccentColor;
                existing.IsDarkMode = preferences.IsDarkMode;
                existing.PresetTheme = preferences.PresetTheme;
                existing.BackgroundColor = preferences.BackgroundColor;
                existing.TextColor = preferences.TextColor;
                existing.SurfaceColor = preferences.SurfaceColor;
                existing.LastModified = DateTime.Now;
                
                context.ThemePreferences.Update(existing);
            }
            else
            {
                // Create new
                preferences.LastModified = DateTime.Now;
                context.ThemePreferences.Add(preferences);
            }
            
            await context.SaveChangesAsync();
            
            _currentPreferences = preferences;
            _isDarkMode = preferences.IsDarkMode;
            
            OnThemeChanged?.Invoke();
            
            System.Diagnostics.Debug.WriteLine($"? Theme preferences saved: {preferences.PresetTheme}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error saving theme preferences: {ex.Message}");
            throw;
        }
    }

    public MudTheme GenerateCustomTheme(UserThemePreferences preferences)
    {
        return new MudTheme
        {
            PaletteLight = new PaletteLight
            {
                Primary = preferences.PrimaryColor,
                Secondary = preferences.SecondaryColor,
                Tertiary = preferences.AccentColor,
                AppbarBackground = preferences.PrimaryColor,
                Background = preferences.BackgroundColor,
                Surface = preferences.SurfaceColor,
                TextPrimary = preferences.TextColor
            },
            PaletteDark = new PaletteDark
            {
                Primary = preferences.PrimaryColor,
                Secondary = preferences.SecondaryColor,
                Tertiary = preferences.AccentColor,
                AppbarBackground = preferences.PrimaryColor,
                Background = "#1e1e1e",
                Surface = "#2d2d30",
                TextPrimary = "#ffffff"
            }
        };
    }

    private void LoadThemePreferences()
    {
        Task.Run(async () =>
        {
            await GetThemePreferencesAsync();
        });
    }

    private MudTheme GetPresetTheme(string presetName)
    {
        return presetName switch
        {
            "Cafe" => new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#8B6F47",
                    Secondary = "#D4A574",
                    Tertiary = "#C19A6B",
                    AppbarBackground = "#8B6F47"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#8B6F47",
                    Secondary = "#D4A574",
                    Tertiary = "#C19A6B",
                    AppbarBackground = "#8B6F47"
                }
            },
            "Ocean" => new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#006994",
                    Secondary = "#00A9CE",
                    Tertiary = "#1BA0D8",
                    AppbarBackground = "#006994"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#006994",
                    Secondary = "#00A9CE",
                    Tertiary = "#1BA0D8",
                    AppbarBackground = "#006994"
                }
            },
            "Forest" => new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#2D5016",
                    Secondary = "#4E7C31",
                    Tertiary = "#7CB342",
                    AppbarBackground = "#2D5016"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#2D5016",
                    Secondary = "#4E7C31",
                    Tertiary = "#7CB342",
                    AppbarBackground = "#2D5016"
                }
            },
            "Sunset" => new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#FF6F00",
                    Secondary = "#FF9800",
                    Tertiary = "#FFC107",
                    AppbarBackground = "#FF6F00"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#FF6F00",
                    Secondary = "#FF9800",
                    Tertiary = "#FFC107",
                    AppbarBackground = "#FF6F00"
                }
            },
            "Lavender" => new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#7E57C2",
                    Secondary = "#9575CD",
                    Tertiary = "#BA68C8",
                    AppbarBackground = "#7E57C2"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#7E57C2",
                    Secondary = "#9575CD",
                    Tertiary = "#BA68C8",
                    AppbarBackground = "#7E57C2"
                }
            },
            _ => new MudTheme() // Default MudBlazor theme
        };
    }
}
