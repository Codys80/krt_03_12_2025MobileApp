using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace krt_03_12_2025MobileApp.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>

        public App()
        {
            //Window.HeightProperty.OverrideMetadata(window[0]);
            //Window.WidthProperty.OverrideMetadata(window[1]);

            //Window.WidthProperty = Window.HeightProperty.OverrideMetadata(window[1]);
            //Window.WidthProperty = Window.HeightProperty.OverrideMetadata(window[1]);
            InitializeComponent();
        }
        //protected override Window CreateWindow(IActivationState? activationState)
        //{

        //    Window window = new Window(new AppShell());
        //    window.heigth = 800;
        //    window.width = 500;
        //    return window;

        //}
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
