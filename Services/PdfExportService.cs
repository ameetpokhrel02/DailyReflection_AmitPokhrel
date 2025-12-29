using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using DailyReflection.Data.Models;
using PdfColors = QuestPDF.Helpers.Colors;
using DailyReflection.Helpers;

namespace DailyReflection.Services;

/// <summary>
/// Service for exporting journal entries to PDF using QuestPDF
/// </summary>
public class PdfExportService : IPdfExportService
{
    public async Task<byte[]> ExportSingleEntryAsync(JournalEntry entry)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(PdfColors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));
                
                // Header
                page.Header().BorderBottom(1).BorderColor(PdfColors.Blue.Medium).PaddingBottom(10)
                    .Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("Daily Reflection Journal")
                                .FontSize(20).Bold().FontColor(PdfColors.Blue.Medium);
                            column.Item().Text($"Exported on {DateTime.Now:MMMM dd, yyyy}")
                                .FontSize(9).FontColor(PdfColors.Grey.Medium);
                        });
                    });
                
                // Content
                page.Content().PaddingVertical(1, Unit.Centimetre).Column(column =>
                {
                    column.Spacing(15);
                    
                    // Entry Title
                    column.Item().Text(entry.Title ?? "Untitled Entry")
                        .FontSize(18).Bold().FontColor(PdfColors.Black);
                    
                    // Metadata Row
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text($"Date: {entry.Date:MMMM dd, yyyy, dddd}").FontSize(10);
                            col.Item().Text($"Mood: {entry.PrimaryMood}").FontSize(10);
                        });
                        
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text($"Words: {entry.WordCount}").FontSize(10).AlignRight();
                            col.Item().Text($"Created: {entry.CreatedAt:h:mm tt}").FontSize(10).AlignRight();
                        });
                    });
                    
                    // Separator
                    column.Item().PaddingVertical(10).LineHorizontal(1).LineColor(PdfColors.Grey.Lighten2);
                    
                    // Content Body
                    column.Item().Border(1).BorderColor(PdfColors.Grey.Lighten2)
                        .Background(PdfColors.Grey.Lighten4)
                        .Padding(15)
                        .Text(entry.Content)
                        .FontSize(11)
                        .LineHeight(1.5f);
                    
                    // Tags (if any)
                    if (!string.IsNullOrEmpty(entry.Tags))
                    {
                        column.Item().PaddingTop(10).Row(row =>
                        {
                            row.AutoItem().Text("Tags: ").FontSize(9).SemiBold();
                            row.RelativeItem().Text(entry.Tags).FontSize(9).FontColor(PdfColors.Blue.Medium);
                        });
                    }
                    
                    // Secondary Moods
                    if (!string.IsNullOrEmpty(entry.SecondaryMood1) || !string.IsNullOrEmpty(entry.SecondaryMood2))
                    {
                        column.Item().Row(row =>
                        {
                            row.AutoItem().Text("Also felt: ").FontSize(9).SemiBold();
                            
                            var moods = new List<string>();
                            if (!string.IsNullOrEmpty(entry.SecondaryMood1)) moods.Add(entry.SecondaryMood1);
                            if (!string.IsNullOrEmpty(entry.SecondaryMood2)) moods.Add(entry.SecondaryMood2);
                            
                            row.RelativeItem().Text(string.Join(", ", moods)).FontSize(9);
                        });
                    }
                });
                
                // Footer
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" | Daily Reflection Journal");
                });
            });
        });
        
        return await Task.Run(() => document.GeneratePdf());
    }
    
    public async Task<byte[]> ExportDateRangeAsync(DateOnly start, DateOnly end, List<JournalEntry> entries)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(PdfColors.White);
                
                // Cover Page
                page.Header().Height(100).Background(PdfColors.Blue.Medium).AlignCenter().AlignMiddle()
                    .Column(column =>
                    {
                        column.Item().Text("Daily Reflection Journal").FontSize(28).Bold().FontColor(PdfColors.White);
                        column.Item().Text($"{start:MMMM dd, yyyy} - {end:MMMM dd, yyyy}")
                            .FontSize(14).FontColor(PdfColors.White);
                        column.Item().Text($"{entries.Count} Entries Exported")
                            .FontSize(12).FontColor(PdfColors.White);
                    });
                
                page.Content().PaddingVertical(1, Unit.Centimetre).Column(column =>
                {
                    // Table of Contents
                    column.Item().PageBreak();
                    column.Item().Text("Table of Contents").FontSize(20).Bold();
                    column.Item().PaddingVertical(10).LineHorizontal(1);
                    
                    foreach (var entry in entries)
                    {
                        column.Item().PaddingVertical(5).Row(row =>
                        {
                            row.RelativeItem().Text($"{entry.Date:MMM dd, yyyy} - {entry.Title ?? "Untitled"}");
                            row.AutoItem().Text($"Page {entries.IndexOf(entry) + 2}").AlignRight();
                        });
                    }
                    
                    // Entries
                    foreach (var entry in entries)
                    {
                        column.Item().PageBreak();
                        column.Spacing(10);
                        
                        column.Item().Text(entry.Title ?? "Untitled Entry").FontSize(18).Bold();
                        column.Item().Text($"{entry.Date:MMMM dd, yyyy, dddd}").FontSize(10).FontColor(PdfColors.Grey.Medium);
                        column.Item().LineHorizontal(1).LineColor(PdfColors.Grey.Lighten2);
                        
                        column.Item().PaddingVertical(10)
                            .Border(1).BorderColor(PdfColors.Grey.Lighten2)
                            .Padding(10)
                            .Text(entry.Content).FontSize(11).LineHeight(1.5f);
                        
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"Mood: {entry.PrimaryMood}").FontSize(9);
                            row.AutoItem().Text($"Words: {entry.WordCount}").FontSize(9);
                        });
                    }
                });
                
                page.Footer().AlignCenter().Text(text =>
                {
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        });
        
        return await Task.Run(() => document.GeneratePdf());
    }
    
    public async Task<byte[]> ExportAllEntriesAsync(List<JournalEntry> entries)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var oldestEntry = entries.Min(e => e.Date);
        
        return await ExportDateRangeAsync(oldestEntry, today, entries);
    }
    
    public async Task<string> SavePdfToFileAsync(byte[] pdfData, string fileName)
    {
        var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var exportFolder = Path.Combine(documentsPath, "DailyReflection", "Exports");
        
        Directory.CreateDirectory(exportFolder);
        
        var filePath = Path.Combine(exportFolder, fileName);
        await File.WriteAllBytesAsync(filePath, pdfData);
        
        return filePath;
    }
    
    public async Task<string?> SavePdfWithPickerAsync(byte[] pdfData, string defaultFileName)
    {
        try
        {
            // Create a temporary file first
            var tempPath = Path.Combine(Path.GetTempPath(), defaultFileName);
            await File.WriteAllBytesAsync(tempPath, pdfData);
            
            // Use MAUI FilePicker to let user choose save location
            var result = await FileSaver.SaveAsync(defaultFileName, tempPath);
            
            // Clean up temp file
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? File picker error: {ex.Message}");
            
            // Fallback to default location if file picker fails
            return await SavePdfToFileAsync(pdfData, defaultFileName);
        }
    }
}
