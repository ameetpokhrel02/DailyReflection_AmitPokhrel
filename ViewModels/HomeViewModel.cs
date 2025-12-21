using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Services;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for the Home page displaying dashboard and quick actions
/// </summary>
public partial class HomeViewModel : ObservableObject
{
    private readonly IJournalEntryService _journalService;
    private readonly IAuthenticationService _authService;

    public HomeViewModel(
        IJournalEntryService journalService,
        IAuthenticationService authService)
    {
        _journalService = journalService;
        _authService = authService;
    }

    [ObservableProperty]
    private int _totalEntries;

    [ObservableProperty]
    private int _currentStreak;

    [ObservableProperty]
    private bool _hasEntryToday;

    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// Load dashboard statistics
    /// </summary>
    [RelayCommand]
    public async Task LoadDashboardAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;
            
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = today.AddYears(-1);
            
            // Load all entries for statistics
            var entries = await _journalService.GetEntriesAsync(startDate, today);
            TotalEntries = entries.Count;
            
            // Check if entry exists for today
            HasEntryToday = _journalService.HasEntryForDate(today);
            
            // Calculate current streak
            CurrentStreak = CalculateStreak(entries, today);
            
            IsLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error loading dashboard: {ex.Message}");
            HasError = true;
            ErrorMessage = "Failed to load dashboard data";
            IsLoading = false;
        }
    }

    /// <summary>
    /// Calculate current journaling streak
    /// </summary>
    private int CalculateStreak(List<Data.Models.JournalEntry> entries, DateOnly today)
    {
        if (!entries.Any()) return 0;

        var sortedDates = entries
            .Select(e => e.Date)
            .OrderByDescending(d => d)
            .ToList();

        int streak = 0;
        var checkDate = today;

        foreach (var entryDate in sortedDates)
        {
            if (entryDate == checkDate)
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }
            else if (entryDate < checkDate.AddDays(-1))
            {
                break;
            }
        }

        return streak;
    }
}
