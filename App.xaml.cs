using System.Windows;

namespace ADBConnect
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Setup any global error handling here
            DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show($"שגיאה לא צפויה: {args.Exception.Message}", "שגיאה", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
        }
    }
}

