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
        
        builder.Services.AddDbContext<JournalDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}")
        );

        // 🔹 Services
        builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>(); // ⭐ NEW: Theme Service for instant theme switching
        builder.Services.AddScoped<IPdfExportService, PdfExportService>(); // ⭐ NEW: PDF Export Service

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

        // 🔹 Initialize database in background (NON-BLOCKING)
        System.Diagnostics.Debug.WriteLine("💾 Scheduling database initialization...");
        _ = Task.Run(async () =>
        {
            try
            {
                // Small delay to let UI thread start
                await Task.Delay(500);
                
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
                await dbContext.Database.EnsureCreatedAsync();
                System.Diagnostics.Debug.WriteLine("✅ Database initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Database initialization error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
            }
        });

        System.Diagnostics.Debug.WriteLine("✅ MAUI app created successfully");
        return app;
    }
}
