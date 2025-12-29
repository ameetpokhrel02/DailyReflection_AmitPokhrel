using DailyReflection.Data.Models;

namespace DailyReflection.Services;

/// <summary>
/// Service interface for exporting journal entries to PDF format
/// </summary>
public interface IPdfExportService
{
    /// <summary>
    /// Export a single journal entry as PDF
    /// </summary>
    Task<byte[]> ExportSingleEntryAsync(JournalEntry entry);
    
    /// <summary>
    /// Export a date range of journal entries as PDF with cover page
    /// </summary>
    Task<byte[]> ExportDateRangeAsync(DateOnly start, DateOnly end, List<JournalEntry> entries);
    
    /// <summary>
    /// Export all journal entries as PDF
    /// </summary>
    Task<byte[]> ExportAllEntriesAsync(List<JournalEntry> entries);
    
    /// <summary>
    /// Save PDF data to file in Documents folder (default location)
    /// </summary>
    Task<string> SavePdfToFileAsync(byte[] pdfData, string fileName);
    
    /// <summary>
    /// Save PDF data to user-chosen location using file picker
    /// </summary>
    Task<string?> SavePdfWithPickerAsync(byte[] pdfData, string defaultFileName);
}
