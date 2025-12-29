namespace DailyReflection.Helpers;

/// <summary>
/// Helper class for saving files with user-chosen location on different platforms
/// </summary>
public static class FileSaver
{
    /// <summary>
    /// Save a file with user choosing the location
    /// </summary>
    /// <param name="defaultFileName">Default filename to suggest</param>
    /// <param name="sourceFilePath">Source file path to save</param>
    /// <returns>The path where file was saved, or null if cancelled</returns>
    public static async Task<string?> SaveAsync(string defaultFileName, string sourceFilePath)
    {
#if WINDOWS
        return await SaveWindowsAsync(defaultFileName, sourceFilePath);
#elif ANDROID
        return await SaveAndroidAsync(defaultFileName, sourceFilePath);
#elif IOS || MACCATALYST
        return await SaveAppleAsync(defaultFileName, sourceFilePath);
#else
        // Fallback: copy to Downloads folder
        var downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var downloadsFolder = Path.Combine(downloadsPath, "Downloads");
        Directory.CreateDirectory(downloadsFolder);
        var destinationPath = Path.Combine(downloadsFolder, defaultFileName);
        File.Copy(sourceFilePath, destinationPath, overwrite: true);
        return destinationPath;
#endif
    }

#if WINDOWS
    private static async Task<string?> SaveWindowsAsync(string defaultFileName, string sourceFilePath)
    {
        try
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();
            
            // Get the current window handle
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(Application.Current.Windows[0].Handler.PlatformView);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            
            // Set file type filter
            picker.FileTypeChoices.Add("PDF Document", new List<string> { ".pdf" });
            picker.SuggestedFileName = defaultFileName;
            picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
            
            // Show the picker
            var file = await picker.PickSaveFileAsync();
            
            if (file != null)
            {
                // Copy the file to chosen location
                File.Copy(sourceFilePath, file.Path, overwrite: true);
                return file.Path;
            }
            
            return null; // User cancelled
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Windows file picker error: {ex.Message}");
            return null;
        }
    }
#endif

#if ANDROID
    private static async Task<string?> SaveAndroidAsync(string defaultFileName, string sourceFilePath)
    {
        try
        {
            // On Android, save to Downloads folder (public)
            var downloadsPath = Android.OS.Environment.GetExternalStoragePublicDirectory(
                Android.OS.Environment.DirectoryDownloads)?.AbsolutePath;
            
            if (string.IsNullOrEmpty(downloadsPath))
            {
                downloadsPath = Path.Combine(
                    Android.App.Application.Context.GetExternalFilesDir(null)?.AbsolutePath ?? string.Empty,
                    "Downloads");
            }
            
            Directory.CreateDirectory(downloadsPath);
            var destinationPath = Path.Combine(downloadsPath, defaultFileName);
            
            File.Copy(sourceFilePath, destinationPath, overwrite: true);
            
            // Notify the media scanner about the new file
            var mediaScanIntent = new Android.Content.Intent(Android.Content.Intent.ActionMediaScannerScanFile);
            mediaScanIntent.SetData(Android.Net.Uri.FromFile(new Java.IO.File(destinationPath)));
            Android.App.Application.Context.SendBroadcast(mediaScanIntent);
            
            return destinationPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Android file save error: {ex.Message}");
            return null;
        }
    }
#endif

#if IOS || MACCATALYST
    private static async Task<string?> SaveAppleAsync(string defaultFileName, string sourceFilePath)
    {
        try
        {
            // On iOS/macOS, save to app's Documents folder (accessible via Files app)
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var destinationPath = Path.Combine(documentsPath, defaultFileName);
            
            File.Copy(sourceFilePath, destinationPath, overwrite: true);
            
            return destinationPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"? Apple file save error: {ex.Message}");
            return null;
        }
    }
#endif
}
