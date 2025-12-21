using DailyReflection.Data;
using DailyReflection.Data.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace DailyReflection.Services;

/// <summary>
/// Implementation of authentication service with BCrypt hashing
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private bool _isAuthenticated = false;

    public AuthenticationService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public bool IsAuthenticated 
    { 
        get => _isAuthenticated;
        private set => _isAuthenticated = value;
    }

    public void SetAuthenticated(bool value)
    {
        _isAuthenticated = value;
    }

    /// <summary>
    /// Check if this is the first time the app is being used
    /// </summary>
    public async Task<bool> IsFirstTimeSetupAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
        var credentials = await context.UserCredentials.FirstOrDefaultAsync();
        return credentials == null || credentials.IsFirstTime;
    }

    /// <summary>
    /// Set up a new PIN (first-time setup)
    /// </summary>
    public async Task<bool> SetupPinAsync(string pin)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(pin) || pin.Length < 4)
                return false;

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            
            var credentials = await context.UserCredentials.FirstOrDefaultAsync();
            
            if (credentials == null)
            {
                credentials = new UserCredentials
                {
                    Id = 1,
                    PinHash = BCrypt.Net.BCrypt.HashPassword(pin),
                    CreatedAt = DateTime.Now,
                    IsFirstTime = false
                };
                context.UserCredentials.Add(credentials);
            }
            else
            {
                credentials.PinHash = BCrypt.Net.BCrypt.HashPassword(pin);
                credentials.IsFirstTime = false;
            }

            await context.SaveChangesAsync();
            _isAuthenticated = true;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validate entered PIN against stored hash
    /// </summary>
    public async Task<bool> ValidatePinAsync(string pin)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(pin))
                return false;

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            
            var credentials = await context.UserCredentials.FirstOrDefaultAsync();
            
            if (credentials == null)
                return false;

            bool isValid = BCrypt.Net.BCrypt.Verify(pin, credentials.PinHash);
            
            if (isValid)
            {
                _isAuthenticated = true;
                await UpdateLastLoginAsync();
            }

            return isValid;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Update last login timestamp
    /// </summary>
    public async Task UpdateLastLoginAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
        
        var credentials = await context.UserCredentials.FirstOrDefaultAsync();
        if (credentials != null)
        {
            credentials.LastLoginAt = DateTime.Now;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Delete user credentials (reset to first-time setup)
    /// </summary>
    public async Task<bool> DeleteUserCredentialsAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            
            var credentials = await context.UserCredentials.FirstOrDefaultAsync();
            if (credentials != null)
            {
                context.UserCredentials.Remove(credentials);
                await context.SaveChangesAsync();
                _isAuthenticated = false;
                System.Diagnostics.Debug.WriteLine("? User credentials deleted successfully");
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error deleting credentials: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Change PIN by verifying old PIN first
    /// </summary>
    public async Task<bool> ChangePinAsync(string oldPin, string newPin)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(oldPin) || string.IsNullOrWhiteSpace(newPin))
                return false;

            if (newPin.Length < 4)
                return false;

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            
            var credentials = await context.UserCredentials.FirstOrDefaultAsync();
            if (credentials == null)
                return false;

            // Verify old PIN
            bool isOldPinValid = BCrypt.Net.BCrypt.Verify(oldPin, credentials.PinHash);
            if (!isOldPinValid)
            {
                System.Diagnostics.Debug.WriteLine("? Old PIN verification failed");
                return false;
            }

            // Update to new PIN
            credentials.PinHash = BCrypt.Net.BCrypt.HashPassword(newPin);
            await context.SaveChangesAsync();
            
            System.Diagnostics.Debug.WriteLine("? PIN changed successfully");
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error changing PIN: {ex.Message}");
            return false;
        }
    }
}
