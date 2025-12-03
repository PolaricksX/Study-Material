using System.Configuration;
using System.Data;
using System.Windows;

namespace CSConferenceApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string OrganizerFile { get; private set; } = "./AppData/Organizers.csv";

        private void Application_DispatcherUnhandledException(object sender, 
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                $"Unhandled Exception {e.Exception.Message}", "Error Occurred",
                MessageBoxButton.OK, MessageBoxImage.Error);

            //Take action: close app or keep open
            e.Handled = true;
        }
    }

}
