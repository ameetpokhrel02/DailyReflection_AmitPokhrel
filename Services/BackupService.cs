using System.Text.Json;
using System.Text.Json.Serialization;
using DailyReflection.Data.Models;

namespace DailyReflection.Services;

/// <summary>
/// Service for backing up and restoring journal data to/from JSON files
/// </summary>
public class BackupService : IBackupService
{
    private readonly IJournalEntryService _journalService;
    private readonly string _backupDirectory;

    public BackupService(IJournalEntryService journalService)
    {
        _journalService = journalService;
        
        var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        _backupDirectory = Path.Combine(documentsPath, "DailyReflection", "Backups");
        
        // Ensure backup directory exists
        Directory.CreateDirectory(_backupDirectory);
    }

    public async Task<string> CreateBackupAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("?? Starting backup creation...");
            
            // Get all entries
            var entries = await _journalService.GetEntriesAsync(
                DateOnly.MinValue,
                DateOnly.FromDateTime(DateTime.Today));
            
            System.Diagnostics.Debug.WriteLine($"?? Found {entries.Count} entries to backup");
            
            // Create backup object
            var backup = new BackupData
            {
                Version = "1.0",
                AppVersion = "1.0.0",
                ExportedAt = DateTime.Now,
                EntryCount = entries.Count,
                Entries = entries,
                BackupId = Guid.NewGuid().ToString()
            };
            
            // Serialize to JSON with indentation for readability
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.Never
            };
            
            var json = JsonSerializer.Serialize(backup, options);
            
            // Generate filename with timestamp
            var fileName = $"DailyReflection_Backup_{DateTime.Now:yyyy-MM-dd_HHmmss}.json";
            var filePath = Path.Combine(_backupDirectory, fileName);
            
            // Write to file
            await File.WriteAllTextAsync(filePath, json);
            
            System.Diagnostics.Debug.WriteLine($"? Backup created successfully: {filePath}");
            System.Diagnostics.Debug.WriteLine($"? File size: {new FileInfo(filePath).Length} bytes");
            
            return filePath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Backup creation failed: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"? Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<bool> RestoreBackupAsync(string backupFilePath)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"?? Starting restore from: {backupFilePath}");
            
            // Validate file exists
            if (!File.Exists(backupFilePath))
            {
                System.Diagnostics.Debug.WriteLine("? Backup file not found");
                return false;
            }
            
            // Read JSON file
            var json = await File.ReadAllTextAsync(backupFilePath);
            
            // Deserialize
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            var backup = JsonSerializer.Deserialize<BackupData>(json, options);
            
            if (backup == null || backup.Entries == null)
            {
                System.Diagnostics.Debug.WriteLine("? Invalid backup file format");
                return false;
            }
            
            System.Diagnostics.Debug.WriteLine($"?? Backup version: {backup.Version}");
            System.Diagnostics.Debug.WriteLine($"?? Backup date: {backup.ExportedAt}");
            System.Diagnostics.Debug.WriteLine($"?? Entry count: {backup.EntryCount}");
            
            // Restore entries
            int restored = 0;
            int skipped = 0;
            
            foreach (var entry in backup.Entries)
            {
                try
                {
                    // Simply add or update - the service will handle existing entries
                    await _journalService.AddOrUpdateEntryAsync(entry);
                    restored++;
                    
                    System.Diagnostics.Debug.WriteLine($"? Restored entry: {entry.Date}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"? Failed to restore entry {entry.Date}: {ex.Message}");
                    skipped++;
                }
            }
            
            System.Diagnostics.Debug.WriteLine($"? Restore complete: {restored} restored, {skipped} skipped");
            
            return restored > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Restore failed: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"? Stack trace: {ex.StackTrace}");
            return false;
        }
    }

    public async Task<List<BackupInfo>> GetBackupHistoryAsync()
    {
        try
        {
            var backups = new List<BackupInfo>();
            
            if (!Directory.Exists(_backupDirectory))
            {
                System.Diagnostics.Debug.WriteLine("?? Backup directory doesn't exist yet");
                return backups;
            }
            
            var files = Directory.GetFiles(_backupDirectory, "*.json")
                .OrderByDescending(f => f);
            
            foreach (var file in files)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    
                    // Try to read entry count from backup file
                    var json = await File.ReadAllTextAsync(file);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var backup = JsonSerializer.Deserialize<BackupData>(json, options);
                    
                    backups.Add(new BackupInfo
                    {
                        FileName = fileInfo.Name,
                        FilePath = file,
                        CreatedAt = fileInfo.CreationTime,
                        SizeInBytes = fileInfo.Length,
                        EntryCount = backup?.EntryCount ?? 0
                    });
                    
                    System.Diagnostics.Debug.WriteLine($"?? Found backup: {fileInfo.Name} ({fileInfo.Length} bytes)");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"?? Error reading backup file {file}: {ex.Message}");
                    // Skip corrupted files
                }
            }
            
            System.Diagnostics.Debug.WriteLine($"?? Total backups found: {backups.Count}");
            
            return backups;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error getting backup history: {ex.Message}");
            return new List<BackupInfo>();
        }
    }

    public async Task<bool> DeleteBackupAsync(string backupFilePath)
    {
        try
        {
            if (File.Exists(backupFilePath))
            {
                File.Delete(backupFilePath);
                System.Diagnostics.Debug.WriteLine($"??? Deleted backup: {backupFilePath}");
                return true;
            }
            
            System.Diagnostics.Debug.WriteLine($"?? Backup file not found: {backupFilePath}");
            return false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error deleting backup: {ex.Message}");
            return false;
        }
    }

    public long GetBackupFileSize(string backupFilePath)
    {
        try
        {
            if (File.Exists(backupFilePath))
            {
                return new FileInfo(backupFilePath).Length;
            }
            return 0;
        }
        catch
        {
            return 0;
        }
    }
}

/// <summary>
/// Internal class for backup data structure
/// </summary>
internal class BackupData
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0";
    
    [JsonPropertyName("appVersion")]
    public string AppVersion { get; set; } = "1.0.0";
    
    [JsonPropertyName("exportedAt")]
    public DateTime ExportedAt { get; set; }
    
    [JsonPropertyName("backupId")]
    public string BackupId { get; set; } = string.Empty;
    
    [JsonPropertyName("entryCount")]
    public int EntryCount { get; set; }
    
    [JsonPropertyName("entries")]
    public List<JournalEntry> Entries { get; set; } = new();
}
