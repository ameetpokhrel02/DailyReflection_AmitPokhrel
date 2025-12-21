namespace DailyReflection
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🔵 MainPage constructor called");
                InitializeComponent();
                System.Diagnostics.Debug.WriteLine("✅ MainPage initialized successfully");
                
                // Log BlazorWebView initialization
                if (blazorWebView != null)
                {
                    System.Diagnostics.Debug.WriteLine("✅ BlazorWebView found");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("❌ BlazorWebView is null!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MainPage initialization error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            System.Diagnostics.Debug.WriteLine("👀 MainPage appearing");
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            System.Diagnostics.Debug.WriteLine("👋 MainPage disappearing");
        }
    }
}
