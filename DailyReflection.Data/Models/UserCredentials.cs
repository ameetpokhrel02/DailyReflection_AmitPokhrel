namespace DailyReflection.Data.Models;

/// <summary>
/// Represents user credentials for PIN-based authentication
/// </summary>
public class UserCredentials
{
    public int Id { get; set; } = 1; // Single user system
    public string PinHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }
    public bool IsFirstTime { get; set; } = true;
}
