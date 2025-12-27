using System.Windows;

namespace Music_Player_Musica_
{
    public partial class App : Application
    {
        private LoginWindow loginWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            loginWindow = new LoginWindow();
            loginWindow.LoginSuccess += OnLoginSuccess;
            loginWindow.Show();
        }

        private void OnLoginSuccess(int userId)
        {
            MainWindow main = new MainWindow();
            main.CurrentUserId = userId;
            main.UpdateProfileDisplay();

            Current.MainWindow = main;
            main.Show();

            loginWindow.Close();
        }
    }
}