using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Data.Models;
using DailyReflection.Services;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for Timeline page with search and filter capabilities
/// </summary>
public partial class TimelineViewModel : ObservableObject
{
    private readonly IJournalEntryService _journalService;

    public TimelineViewModel(IJournalEntryService journalService)
    {
        _journalService = journalService;
    }

    [ObservableProperty]
    private List<JournalEntry> _allEntries = new();

    [ObservableProperty]
    private List<JournalEntry> _filteredEntries = new();

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    [ObservableProperty]
    private string _selectedFilter = "all";

    [ObservableProperty]
    private string? _selectedMoodFilter;

    [ObservableProperty]
    private DateOnly? _startDateFilter;

    [ObservableProperty]
    private DateOnly? _endDateFilter;

    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// Load all entries
    /// </summary>
    [RelayCommand]
    public async Task LoadEntriesAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;

            System.Diagnostics.Debug.WriteLine("?? Loading timeline entries...");

            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = today.AddYears(-1);

            AllEntries = await _journalService.GetEntriesAsync(startDate, today);
            
            System.Diagnostics.Debug.WriteLine($"? Loaded {AllEntries.Count} entries");

            ApplyFilters();
            
            IsLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error loading entries: {ex.Message}");
            HasError = true;
            ErrorMessage = $"Failed to load entries: {ex.Message}";
            IsLoading = false;
        }
    }

    /// <summary>
    /// Apply all active filters
    /// </summary>
    [RelayCommand]
    public void ApplyFilters()
    {
        try
        {
            var query = AllEntries.AsEnumerable();

            // Time-based filter
            var today = DateOnly.FromDateTime(DateTime.Today);
            query = SelectedFilter switch
            {
                "week" => query.Where(e => e.Date >= today.AddDays(-7)),
                "month" => query.Where(e => e.Date >= today.AddMonths(-1)),
                "year" => query.Where(e => e.Date >= today.AddYears(-1)),
                _ => query
            };

            // Search filter
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                var term = SearchTerm.ToLower();
                query = query.Where(e =>
                    (e.Title != null && e.Title.ToLower().Contains(term)) ||
                    e.Content.ToLower().Contains(term) ||
                    (e.Tags != null && e.Tags.ToLower().Contains(term)));
            }

            // Mood filter
            if (!string.IsNullOrWhiteSpace(SelectedMoodFilter))
            {
                query = query.Where(e =>
                    e.PrimaryMood == SelectedMoodFilter ||
                    e.SecondaryMood1 == SelectedMoodFilter ||
                    e.SecondaryMood2 == SelectedMoodFilter);
            }

            // Date range filter
            if (StartDateFilter.HasValue)
            {
                query = query.Where(e => e.Date >= StartDateFilter.Value);
            }

            if (EndDateFilter.HasValue)
            {
                query = query.Where(e => e.Date <= EndDateFilter.Value);
            }

            FilteredEntries = query
                .OrderByDescending(e => e.Date)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"?? Filtered to {FilteredEntries.Count} entries");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Filter error: {ex.Message}");
        }
    }

    /// <summary>
    /// Clear all filters
    /// </summary>
    [RelayCommand]
    public void ClearFilters()
    {
        SearchTerm = string.Empty;
        SelectedFilter = "all";
        SelectedMoodFilter = null;
        StartDateFilter = null;
        EndDateFilter = null;
        ApplyFilters();
    }

    /// <summary>
    /// Get preview text for an entry
    /// </summary>
    public string GetPreview(string content, int maxLength = 150)
    {
        if (string.IsNullOrEmpty(content))
            return "No content";

        return content.Length > maxLength 
            ? content.Substring(0, maxLength) + "..." 
            : content;
    }

    partial void OnSearchTermChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedMoodFilterChanged(string? value)
    {
        ApplyFilters();
    }
}
