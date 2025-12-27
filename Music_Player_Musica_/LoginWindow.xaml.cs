using System;
using System.Windows;

namespace Music_Player_Musica_
{
    public partial class LoginWindow : Window
    {
        public event Action<int> LoginSuccess;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            int? userId = DbHelper.LoginUser(login, password);

            if (userId.HasValue)
            {
                LoginSuccess?.Invoke(userId.Value);
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow reg = new RegisterWindow();
            reg.ShowDialog();
            LoginSuccess?.Invoke(0);
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            LoginSuccess?.Invoke(0);
        }
    }
}