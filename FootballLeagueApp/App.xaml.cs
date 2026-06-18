using System.Windows;
using FootballLeagueApp.Views;

namespace FootballLeagueApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            LoginWindow loginWindow = new LoginWindow();

            bool? result = loginWindow.ShowDialog();

            if (result == true && loginWindow.AuthorizedUser != null)
            {
                MainWindow mainWindow = new MainWindow(loginWindow.AuthorizedUser);

                MainWindow = mainWindow;
                ShutdownMode = ShutdownMode.OnMainWindowClose;

                mainWindow.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }
}