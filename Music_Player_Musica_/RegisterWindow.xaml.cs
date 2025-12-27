using System.Windows;

namespace Music_Player_Musica_
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();
            string password = txtPassword.Password.Trim();
            string confirm = txtConfirm.Password.Trim();

            if (string.IsNullOrWhiteSpace(username))
                string.IsNullOrWhiteSpace(email);
                string.IsNullOrWhiteSpace(password);
                 string.IsNullOrWhiteSpace(confirm);
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!");
                return;
            }
            if (!email.EndsWith("@gmail.com") && !email.EndsWith("@mail.ru"))
            {
                MessageBox.Show("Разрешены только почты на gmail.com или mail.ru!");
                return;
            }

            bool success = DbHelper.RegisterUser(username, email, password);

            if (success)
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.");
                Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином или почтой уже существует!");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}