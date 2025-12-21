using System.ComponentModel.DataAnnotations;

namespace DailyReflection.Data.Models;

/// <summary>
/// Model for storing user theme preferences
/// </summary>
public class UserThemePreferences
{
    [Key]
    public int Id { get; set; } = 1; // Single row for user preferences
    
    public string PrimaryColor { get; set; } = "#5b7ce8"; // Default blue
    public string SecondaryColor { get; set; } = "#26c6da"; // Default cyan
    public string AccentColor { get; set; } = "#FF5722"; // Default orange
    
    public bool IsDarkMode { get; set; } = false;
    
    public string PresetTheme { get; set; } = "Default"; // Default, Cafe, Ocean, Forest, Sunset, Lavender, Custom
    
    public DateTime LastModified { get; set; } = DateTime.Now;
    
    // Additional theme properties
    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string TextColor { get; set; } = "#000000";
    public string SurfaceColor { get; set; } = "#F5F5F5";
}
