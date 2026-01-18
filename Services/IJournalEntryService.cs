using DailyReflection.Data.Models;

namespace DailyReflection.Services;

/// <summary>
/// Interface for journal entry operations with search and filter capabilities
/// </summary>
public interface IJournalEntryService
{
    // Basic CRUD operations
    bool HasEntryForDate(DateOnly date);
    Task<List<JournalEntry>> GetEntriesAsync(DateOnly start, DateOnly end);
    Task<JournalEntry?> GetEntryAsync(DateOnly date);
    Task AddOrUpdateEntryAsync(JournalEntry entry);
    Task DeleteEntryAsync(DateOnly date);
    
    // Restore soft-deleted entry
    Task<bool> RestoreEntryAsync(DateOnly date);
    
    // Event fired when entries change (create/update/delete/restore)
    event Action? EntriesChanged;
    
    // Search functionality
    Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm);
    
    // Filter functionality
    Task<List<JournalEntry>> FilterEntriesAsync(JournalFilterOptions filters);
    
    // Statistics
    Task<int> GetTotalEntriesCountAsync();
    Task<Dictionary<string, int>> GetMoodStatisticsAsync(DateOnly startDate, DateOnly endDate);
}

/// <summary>
/// Options for filtering journal entries
/// </summary>
public class JournalFilterOptions
{
    public string? SearchTerm { get; set; }
    public string? Mood { get; set; }
    public List<string>? Tags { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
