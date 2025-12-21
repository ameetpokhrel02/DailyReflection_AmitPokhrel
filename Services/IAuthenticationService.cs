using DailyReflection.Data.Models;

namespace DailyReflection.Services;

/// <summary>
/// Interface for authentication operations
/// </summary>
public interface IAuthenticationService
{
    Task<bool> IsFirstTimeSetupAsync();
    Task<bool> SetupPinAsync(string pin);
    Task<bool> ValidatePinAsync(string pin);
    Task UpdateLastLoginAsync();
    Task<bool> DeleteUserCredentialsAsync();
    Task<bool> ChangePinAsync(string oldPin, string newPin);
    bool IsAuthenticated { get; }
    void SetAuthenticated(bool value);
}
