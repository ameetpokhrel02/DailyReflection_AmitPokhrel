using DailyReflection;
using DailyReflection.Data;
using DailyReflection.Services;
using DailyReflection.ViewModels;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // ⭐ Configure QuestPDF License (Community License for non-commercial use)
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        System.Diagnostics.Debug.WriteLine("✅ QuestPDF Community License configured");
        
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // 🔹 BlazorWebView (CRITICAL!)
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddMudServices();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        System.Diagnostics.Debug.WriteLine("🔧 BlazorWebView Developer Tools enabled");
#endif

        // 🔹 Database (SQLite)
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db3");
        System.Diagnostics.Debug.WriteLine($"📊 Database Path: {dbPath}");
        
        builder.Services.AddDbContextFactory<JournalDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}")
        );
        
        builder.Services.AddDbContext<JournalDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}")
        );

        // 🔹 Services
        builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>(); // ⭐ NEW: Theme Service for instant theme switching
        builder.Services.AddScoped<IPdfExportService, PdfExportService>(); // ⭐ NEW: PDF Export Service
        builder.Services.AddScoped<IBackupService, BackupService>(); // ⭐ NEW: Backup/Restore Service

        // 🔹 ViewModels - MVVM Architecture
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<TodayEntryViewModel>();
        builder.Services.AddTransient<CalendarViewModel>();
        builder.Services.AddTransient<TimelineViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // 🔹 MudBlazor
        builder.Services.AddMudServices();

        // 🔹 MAUI XAML page
        builder.Services.AddSingleton<MainPage>();

        System.Diagnostics.Debug.WriteLine("🚀 Building MAUI app...");
        var app = builder.Build();

        // 🔹 Initialize database SYNCHRONOUSLY before app starts
        System.Diagnostics.Debug.WriteLine("💾 Initializing database...");
        try
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
            
            // Check if ThemePreferences table exists, if not, recreate database
            try
            {
                var canQuery = dbContext.ThemePreferences.Any();
                System.Diagnostics.Debug.WriteLine("✅ ThemePreferences table exists");
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ ThemePreferences table missing - recreating database");
                dbContext.Database.EnsureDeleted();
                dbContext.Database.EnsureCreated();
                System.Diagnostics.Debug.WriteLine("✅ Database recreated with all tables");
            }
            
            dbContext.Database.EnsureCreated();
            System.Diagnostics.Debug.WriteLine("✅ Database initialized successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ Database initialization error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
        }

        System.Diagnostics.Debug.WriteLine("✅ MAUI app created successfully");
        return app;
    }
}
