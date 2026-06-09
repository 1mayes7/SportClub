using System.Windows;

namespace SportClub
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Проверка логина и пароля 
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (login == "admin" && password == "12345")
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка авторизации. Проверьте логин и пароль",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                txtLogin.Clear();
                txtPassword.Clear();
                txtLogin.Focus();
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}