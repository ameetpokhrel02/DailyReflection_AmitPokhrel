using DailyReflection.Data;
using DailyReflection.Data.Models;
using DailyReflection.Services;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace DailyReflection.Services;

/// <summary>
/// Implementation of journal entry service with EF Core
/// Enhanced with search, filter, and statistics capabilities
/// </summary >
public class JournalEntryService : IJournalEntryService
{
    private readonly JournalDbContext _context;

    public JournalEntryService(JournalDbContext context)
    {
        _context = context;
    }

    public event Action? EntriesChanged;

    private void OnEntriesChanged()
    {
        try { EntriesChanged?.Invoke(); } catch { }
    }

    /// <summary>
    /// Ensure soft-delete columns exist in SQLite database. Adds columns if missing.
    /// This is idempotent and safe to call multiple times.
    /// </summary>
    private async Task EnsureSoftDeleteColumnsAsync()
    {
        try
        {
            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            // Check existing columns
            using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = "PRAGMA table_info('JournalEntries');";
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = await checkCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    // column name is at index 1
                    var name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                    if (!string.IsNullOrEmpty(name))
                        existingColumns.Add(name);
                }
            }

            // Add IsDeleted if missing
            if (!existingColumns.Contains("IsDeleted"))
            {
                using var alterCmd = conn.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE JournalEntries ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0;";
                try { await alterCmd.ExecuteNonQueryAsync(); } catch { /* ignore if fails */ }
            }

            // Add DeletedAt if missing
            if (!existingColumns.Contains("DeletedAt"))
            {
                using var alterCmd2 = conn.CreateCommand();
                alterCmd2.CommandText = "ALTER TABLE JournalEntries ADD COLUMN DeletedAt TEXT;";
                try { await alterCmd2.ExecuteNonQueryAsync(); } catch { /* ignore if fails */ }
            }

            await conn.CloseAsync();
        }
        catch (Exception ex)
        {
            // If we cannot modify schema, log and continue. Calls will still fail until DB is migrated.
            System.Diagnostics.Debug.WriteLine($"? EnsureSoftDeleteColumnsAsync error: {ex.Message}");
        }
    }

    public bool HasEntryForDate(DateOnly date)
    {
        // This is synchronous; try to query excluding deleted entries. If DB missing column, fall back to safer check.
        try
        {
            return _context.JournalEntries.Any(e => e.Date == date && !EF.Property<bool>(e, "IsDeleted"));
        }
        catch
        {
            // Fallback without checking IsDeleted (older DB)
            return _context.JournalEntries.Any(e => e.Date == date);
        }
    }

    public async Task<List<JournalEntry>> GetEntriesAsync(DateOnly start, DateOnly end)
    {
        await EnsureSoftDeleteColumnsAsync();

        return await _context.JournalEntries
            .Where(e => e.Date >= start && e.Date <= end && !EF.Property<bool>(e, "IsDeleted"))
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryAsync(DateOnly date)
    {
        await EnsureSoftDeleteColumnsAsync();

        return await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == date && !EF.Property<bool>(e, "IsDeleted"));
    }

    public async Task AddOrUpdateEntryAsync(JournalEntry entry)
    {
        await EnsureSoftDeleteColumnsAsync();

        var existing = await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == entry.Date);

        if (existing != null)
        {
            // Update existing entry
            existing.Title = entry.Title;
            existing.Content = entry.Content;
            existing.PrimaryMood = entry.PrimaryMood;
            existing.SecondaryMood1 = entry.SecondaryMood1;
            existing.SecondaryMood2 = entry.SecondaryMood2;
            existing.Tags = entry.Tags;
            existing.UpdatedAt = DateTime.Now;
            existing.WordCount = CalculateWordCount(entry.Content);
            // Clear soft-delete if updating
            try { existing.IsDeleted = false; existing.DeletedAt = null; } catch { }
        }
        else
        {
            // Create new entry
            entry.CreatedAt = DateTime.Now;
            entry.UpdatedAt = DateTime.Now;
            entry.WordCount = CalculateWordCount(entry.Content);
            _context.JournalEntries.Add(entry);
        }

        await _context.SaveChangesAsync();
        OnEntriesChanged();
    }

    // Soft-delete: mark entry as deleted
    public async Task DeleteEntryAsync(DateOnly date)
    {
        await EnsureSoftDeleteColumnsAsync();

        var entry = await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == date && !EF.Property<bool>(e, "IsDeleted"));

        if (entry != null)
        {
            try
            {
                entry.IsDeleted = true;
                entry.DeletedAt = DateTime.Now;
            }
            catch
            {
                // If direct properties do not exist in DB mapping, try to set via EF.Property (won't work), ignore
            }

            await _context.SaveChangesAsync();
            OnEntriesChanged();
        }
    }

    // Restore a soft-deleted entry
    public async Task<bool> RestoreEntryAsync(DateOnly date)
    {
        await EnsureSoftDeleteColumnsAsync();

        var entry = await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == date && EF.Property<bool>(e, "IsDeleted"));

        if (entry != null)
        {
            try
            {
                entry.IsDeleted = false;
                entry.DeletedAt = null;
                entry.UpdatedAt = DateTime.Now;
            }
            catch { }

            await _context.SaveChangesAsync();
            OnEntriesChanged();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Search entries by title, content, or tags
    /// </summary>
    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        await EnsureSoftDeleteColumnsAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = today.AddYears(-1);
            return await GetEntriesAsync(startDate, today);
        }

        var term = searchTerm.ToLower().Trim();

        return await _context.JournalEntries
            .Where(e => !EF.Property<bool>(e, "IsDeleted") && (
                (e.Title != null && e.Title.ToLower().Contains(term)) ||
                e.Content.ToLower().Contains(term) ||
                (e.Tags != null && e.Tags.ToLower().Contains(term))))
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    /// <summary>
    /// Filter entries by multiple criteria
    /// </summary>
    public async Task<List<JournalEntry>> FilterEntriesAsync(JournalFilterOptions filters)
    {
        await EnsureSoftDeleteColumnsAsync();

        var query = _context.JournalEntries.AsQueryable();

        // Exclude deleted by default
        query = query.Where(e => !EF.Property<bool>(e, "IsDeleted"));

        // Search term filter
        if (!string.IsNullOrWhiteSpace(filters.SearchTerm))
        {
            var term = filters.SearchTerm.ToLower().Trim();
            query = query.Where(e =>
                (e.Title != null && e.Title.ToLower().Contains(term)) ||
                e.Content.ToLower().Contains(term) ||
                (e.Tags != null && e.Tags.ToLower().Contains(term)));
        }

        // Mood filter
        if (!string.IsNullOrWhiteSpace(filters.Mood))
        {
            query = query.Where(e =>
                e.PrimaryMood == filters.Mood ||
                e.SecondaryMood1 == filters.Mood ||
                e.SecondaryMood2 == filters.Mood);
        }

        // Date range filter
        if (filters.StartDate.HasValue)
        {
            query = query.Where(e => e.Date >= filters.StartDate.Value);
        }

        if (filters.EndDate.HasValue)
        {
            query = query.Where(e => e.Date <= filters.EndDate.Value);
        }

        // Tags filter
        if (filters.Tags != null && filters.Tags.Any())
        {
            query = query.Where(e =>
                e.Tags != null &&
                filters.Tags.Any(tag => e.Tags.Contains(tag, StringComparison.OrdinalIgnoreCase)));
        }

        return await query
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    /// <summary>
    /// Get total count of all entries
    /// </summary>
    public async Task<int> GetTotalEntriesCountAsync()
    {
        await EnsureSoftDeleteColumnsAsync();
        return await _context.JournalEntries.CountAsync(e => !EF.Property<bool>(e, "IsDeleted"));
    }

    /// <summary>
    /// Get mood statistics for a date range
    /// </summary>
    public async Task<Dictionary<string, int>> GetMoodStatisticsAsync(DateOnly startDate, DateOnly endDate)
    {
        await EnsureSoftDeleteColumnsAsync();

        var entries = await _context.JournalEntries
            .Where(e => e.Date >= startDate && e.Date <= endDate && !EF.Property<bool>(e, "IsDeleted"))
            .ToListAsync();

        var moodCounts = new Dictionary<string, int>();

        foreach (var entry in entries)
        {
            // Count primary mood
            if (!string.IsNullOrEmpty(entry.PrimaryMood))
            {
                if (!moodCounts.ContainsKey(entry.PrimaryMood))
                    moodCounts[entry.PrimaryMood] = 0;
                moodCounts[entry.PrimaryMood]++;
            }

            // Count secondary moods
            if (!string.IsNullOrEmpty(entry.SecondaryMood1))
            {
                if (!moodCounts.ContainsKey(entry.SecondaryMood1))
                    moodCounts[entry.SecondaryMood1] = 0;
                moodCounts[entry.SecondaryMood1]++;
            }

            if (!string.IsNullOrEmpty(entry.SecondaryMood2))
            {
                if (!moodCounts.ContainsKey(entry.SecondaryMood2))
                    moodCounts[entry.SecondaryMood2] = 0;
                moodCounts[entry.SecondaryMood2]++;
            }
        }

        return moodCounts.OrderByDescending(x => x.Value)
            .ToDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    /// Calculate word count for entry content
    /// </summary>
    private int CalculateWordCount(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return 0;

        return content.Split(new[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries).Length;
    }
}