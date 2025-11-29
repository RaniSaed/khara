using System;
using System.Windows;
using System.Text.RegularExpressions;

namespace WpfApp1
{
    public partial class SignUp : Window
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                lblMessage.Content = "Please fill in all required fields!";
                lblMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Content = "Please enter a valid email address!";
                lblMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Content = "Passwords do not match!";
                lblMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (password.Length < 6)
            {
                lblMessage.Content = "Password must be at least 6 characters!";
                lblMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            lblMessage.Content = "Registration successful! Redirecting to login...";
            lblMessage.Foreground = System.Windows.Media.Brushes.Green;

            System.Threading.Thread.Sleep(1500);
            LoginUser loginUser = new LoginUser();
            loginUser.Show();
            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            LoginUser loginUser = new LoginUser();
            loginUser.Show();
            this.Close();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}