using DailyReflection.Data.Models;

namespace DailyReflection.Services;

/// <summary>
/// Service interface for backing up and restoring journal data
/// </summary>
public interface IBackupService
{
    /// <summary>
    /// Create a backup of all journal entries as JSON
    /// </summary>
    Task<string> CreateBackupAsync();
    
    /// <summary>
    /// Restore journal entries from a backup file
    /// </summary>
    /// <param name="backupFilePath">Path to the backup JSON file</param>
    /// <returns>True if restore was successful, false otherwise</returns>
    Task<bool> RestoreBackupAsync(string backupFilePath);
    
    /// <summary>
    /// Get list of available backups
    /// </summary>
    Task<List<BackupInfo>> GetBackupHistoryAsync();
    
    /// <summary>
    /// Delete a specific backup file
    /// </summary>
    Task<bool> DeleteBackupAsync(string backupFilePath);
    
    /// <summary>
    /// Get backup file size
    /// </summary>
    long GetBackupFileSize(string backupFilePath);
}

/// <summary>
/// Information about a backup file
/// </summary>
public class BackupInfo
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public long SizeInBytes { get; set; }
    public int EntryCount { get; set; }
    
    public string FormattedSize => FormatBytes(SizeInBytes);
    
    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
