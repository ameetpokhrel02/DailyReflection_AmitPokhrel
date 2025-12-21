namespace DailyReflection
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Global exception handler
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var exception = e.ExceptionObject as Exception;
                System.Diagnostics.Debug.WriteLine($"❌ UNHANDLED EXCEPTION: {exception?.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {exception?.StackTrace}");
            };

            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"❌ UNOBSERVED TASK EXCEPTION: {e.Exception.Message}");
                e.SetObserved();
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage()) 
            { 
                Title = "Daily Reflection Journal",
                MinimumWidth = 1000,
                MinimumHeight = 700
            };
            
            System.Diagnostics.Debug.WriteLine("🪟 Window created successfully");
            return window;
        }
    }
}
