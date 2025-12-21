using DailyReflection.Data;
using DailyReflection.Data.Models;
using DailyReflection.Services;
using Microsoft.EntityFrameworkCore;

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

    public bool HasEntryForDate(DateOnly date)
    {
        return _context.JournalEntries.Any(e => e.Date == date);
    }

    public async Task<List<JournalEntry>> GetEntriesAsync(DateOnly start, DateOnly end)
    {
        return await _context.JournalEntries
            .Where(e => e.Date >= start && e.Date <= end)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryAsync(DateOnly date)
    {
        return await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == date);
    }

    public async Task AddOrUpdateEntryAsync(JournalEntry entry)
    {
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
    }

    public async Task DeleteEntryAsync(DateOnly date)
    {
        var entry = await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.Date == date);

        if (entry != null)
        {
            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Search entries by title, content, or tags
    /// </summary>
    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = today.AddYears(-1);
            return await GetEntriesAsync(startDate, today);
        }

        var term = searchTerm.ToLower().Trim();

        return await _context.JournalEntries
            .Where(e =>
                (e.Title != null && e.Title.ToLower().Contains(term)) ||
                e.Content.ToLower().Contains(term) ||
                (e.Tags != null && e.Tags.ToLower().Contains(term)))
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    /// <summary>
    /// Filter entries by multiple criteria
    /// </summary>
    public async Task<List<JournalEntry>> FilterEntriesAsync(JournalFilterOptions filters)
    {
        var query = _context.JournalEntries.AsQueryable();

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
        return await _context.JournalEntries.CountAsync();
    }

    /// <summary>
    /// Get mood statistics for a date range
    /// </summary>
    public async Task<Dictionary<string, int>> GetMoodStatisticsAsync(DateOnly startDate, DateOnly endDate)
    {
        var entries = await _context.JournalEntries
            .Where(e => e.Date >= startDate && e.Date <= endDate)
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