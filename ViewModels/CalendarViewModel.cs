using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Data;
using DailyReflection.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for Calendar page: loads journal entries and manages selected date.
/// </summary>
public partial class CalendarViewModel : ObservableObject
{
    private readonly JournalDbContext _dbContext;

    public CalendarViewModel(JournalDbContext dbContext)
    {
        _dbContext = dbContext;
        CurrentMonth = DateOnly.FromDateTime(DateTime.Today);
        SelectedDate = DateOnly.FromDateTime(DateTime.Today);
    }

    // Current month being displayed
    [ObservableProperty]
    private DateOnly _currentMonth;

    // All journal entries for the current month
    [ObservableProperty]
    private List<JournalEntry> _monthEntries = new();

    // All days in the current month
    [ObservableProperty]
    private List<DateOnly> _days = new();

    // Currently selected date
    [ObservableProperty]
    private DateOnly _selectedDate;

    /// <summary>
    /// Display string for current month and year
    /// </summary>
    public string CurrentMonthYear => CurrentMonth.ToString("MMMM yyyy");

    /// <summary>
    /// Load all entries for the current month
    /// </summary>
    [RelayCommand]
    public async Task LoadEntriesAsync()
    {
        var firstDayOfMonth = new DateOnly(CurrentMonth.Year, CurrentMonth.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

        var entries = await _dbContext.JournalEntries
            .Where(e => e.Date >= firstDayOfMonth && e.Date <= lastDayOfMonth)
            .OrderBy(e => e.Date)
            .ToListAsync();

        MonthEntries = entries;

        // Generate all days in the month
        var daysList = new List<DateOnly>();
        for (var date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
        {
            daysList.Add(date);
        }
        Days = daysList;
    }

    /// <summary>
    /// Check if a given day has an entry
    /// </summary>
    public bool HasEntry(DateOnly date)
    {
        return MonthEntries.Any(e => e.Date == date);
    }

    /// <summary>
    /// Select a date
    /// </summary>
    [RelayCommand]
    public void SelectDay(DateOnly date)
    {
        SelectedDate = date;
    }

    /// <summary>
    /// Navigate to previous month
    /// </summary>
    [RelayCommand]
    public async Task PreviousMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(-1);
        await LoadEntriesAsync();
    }

    /// <summary>
    /// Navigate to next month
    /// </summary>
    [RelayCommand]
    public async Task NextMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(1);
        await LoadEntriesAsync();
    }
}
