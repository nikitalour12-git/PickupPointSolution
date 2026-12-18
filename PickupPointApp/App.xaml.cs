using System.Configuration;
using System.Windows;
using System.Windows.Threading;

namespace PickupPointApp
{
    public partial class App : Application
    {
        /// <summary>Строка подключения из App.config.</summary>
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["PickupPointDB"].ConnectionString; }
        }

        public App()
        {
            DispatcherUnhandledException += OnUnhandledException;
        }

        private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
