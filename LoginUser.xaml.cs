using System;
using System.Windows;

namespace WpfApp1
{
    public partial class LoginUser : Window
    {
        public LoginUser()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = username.Text.Trim();
            string pass = PS.Password;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                ErrorMessage.Content = "Please enter both username and password";
                return;
            }

            if (user == "user" && pass == "1234")
            {
                ErrorMessage.Content = "Login successful!";
                ErrorMessage.Foreground = System.Windows.Media.Brushes.Green;

                System.Threading.Thread.Sleep(500);
                InventoryPage inventoryPage = new InventoryPage();
                inventoryPage.Show();
                this.Close();
            }
            else
            {
                ErrorMessage.Content = "Invalid username or password!";
                ErrorMessage.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void BtnSignUp_Click(object sender, RoutedEventArgs e)
        {
            SignUp signUp = new SignUp();
            signUp.Show();
            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}