using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace TwiStrap
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                SaveError(e.ExceptionObject?.ToString() ?? "Unknown startup error");
            };
        }

        private void App_DispatcherUnhandledException(
            object sender,
            DispatcherUnhandledExceptionEventArgs e)
        {
            SaveError(e.Exception.ToString());

            MessageBox.Show(
                "TWI_STRAP napotkał błąd podczas uruchamiania.\n\n" +
                e.Exception.Message +
                "\n\nSzczegóły zapisano w:\n" +
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TWI_STRAP",
                    "startup-error.txt"),
                "TWI_STRAP - Startup Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }

        private static void SaveError(string error)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TWI_STRAP");

                Directory.CreateDirectory(folder);

                File.WriteAllText(
                    Path.Combine(folder, "startup-error.txt"),
                    DateTime.Now + Environment.NewLine + error);
            }
            catch
            {
                // Ignore logging errors.
            }
        }
    }
}
