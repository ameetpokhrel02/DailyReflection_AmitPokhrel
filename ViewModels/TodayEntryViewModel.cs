using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DailyReflection.Data.Models;
using DailyReflection.Services;

namespace DailyReflection.ViewModels;

/// <summary>
/// ViewModel for Today's Entry page - handles journal entry creation and editing
/// </summary>
public partial class TodayEntryViewModel : ObservableObject
{
    private readonly IJournalEntryService _journalService;

    public TodayEntryViewModel(IJournalEntryService journalService)
    {
        _journalService = journalService;
    }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private string _primaryMood = "Neutral";

    [ObservableProperty]
    private string? _secondaryMood1;

    [ObservableProperty]
    private string? _secondaryMood2;

    [ObservableProperty]
    private string _tags = string.Empty;

    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    private bool _hasExistingEntry;

    [ObservableProperty]
    private bool _isSaving;

    /// <summary>
    /// Word count for the entry content
    /// </summary>
    public int WordCount
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Content))
                return 0;

            return Content.Split(new[] { ' ', '\n', '\r', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }

    /// <summary>
    /// Load today's entry if it exists
    /// </summary>
    [RelayCommand]
    public async Task LoadEntryAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            System.Diagnostics.Debug.WriteLine("?? Loading today's entry...");
            
            var today = DateOnly.FromDateTime(DateTime.Today);
            var entry = await _journalService.GetEntryAsync(today);

            if (entry != null)
            {
                System.Diagnostics.Debug.WriteLine("? Found existing entry");
                Title = entry.Title ?? string.Empty;
                Content = entry.Content;
                PrimaryMood = entry.PrimaryMood;
                SecondaryMood1 = entry.SecondaryMood1;
                SecondaryMood2 = entry.SecondaryMood2;
                Tags = entry.Tags ?? string.Empty;
                HasExistingEntry = true;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("?? No existing entry, ready for new entry");
                HasExistingEntry = false;
            }

            IsLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error loading entry: {ex.Message}");
            HasError = true;
            ErrorMessage = $"Failed to load entry: {ex.Message}";
            IsLoading = false;
        }
    }

    /// <summary>
    /// Save or update today's entry
    /// </summary>
    [RelayCommand]
    public async Task SaveEntryAsync()
    {
        try
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;
            IsSaving = true;

            // Validation
            if (string.IsNullOrWhiteSpace(Content))
            {
                ErrorMessage = "Content is required";
                return;
            }

            if (Content.Length > 10000)
            {
                ErrorMessage = "Content exceeds maximum length of 10,000 characters";
                return;
            }

            if (string.IsNullOrWhiteSpace(PrimaryMood))
            {
                ErrorMessage = "Primary mood is required";
                return;
            }

            System.Diagnostics.Debug.WriteLine("?? Saving entry...");

            var entry = new JournalEntry
            {
                Date = DateOnly.FromDateTime(DateTime.Today),
                Title = Title,
                Content = Content,
                PrimaryMood = PrimaryMood,
                SecondaryMood1 = SecondaryMood1,
                SecondaryMood2 = SecondaryMood2,
                Tags = Tags
            };

            await _journalService.AddOrUpdateEntryAsync(entry);
            
            SuccessMessage = HasExistingEntry 
                ? "Entry updated successfully!" 
                : "Entry saved successfully!";
            
            HasExistingEntry = true;
            
            System.Diagnostics.Debug.WriteLine("? Entry saved successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Error saving entry: {ex.Message}");
            ErrorMessage = $"Failed to save entry: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    /// <summary>
    /// Clear the form
    /// </summary>
    [RelayCommand]
    public void ClearForm()
    {
        Title = string.Empty;
        Content = string.Empty;
        PrimaryMood = "Neutral";
        SecondaryMood1 = null;
        SecondaryMood2 = null;
        Tags = string.Empty;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    /// <summary>
    /// Render markdown to HTML (basic implementation)
    /// </summary>
    public string RenderMarkdown(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;

        var html = markdown
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");

        // Bold
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"\*\*(.+?)\*\*", "<strong>$1</strong>");
        
        // Italic
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"\*(.+?)\*", "<em>$1</em>");

        // Headings
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"^### (.+)$", "<h3>$1</h3>", 
            System.Text.RegularExpressions.RegexOptions.Multiline);
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"^## (.+)$", "<h2>$1</h2>", 
            System.Text.RegularExpressions.RegexOptions.Multiline);
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"^# (.+)$", "<h1>$1</h1>", 
            System.Text.RegularExpressions.RegexOptions.Multiline);

        // Line breaks
        html = html.Replace("\n", "<br/>");

        return html;
    }
}
