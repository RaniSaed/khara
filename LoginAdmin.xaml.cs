using System;
using System.Windows;

namespace WpfApp1
{
    public partial class LoginAdmin : Window
    {
        public LoginAdmin()
        {
            InitializeComponent();
        }

        private void BtnAdminLogin_Click(object sender, RoutedEventArgs e)
        {
            string admin = adminUsername.Text.Trim();
            string pass = adminPS.Password;

            if (string.IsNullOrEmpty(admin) || string.IsNullOrEmpty(pass))
            {
                ErrorMessageAdmin.Content = "Please enter both username and password";
                return;
            }

            if (admin == "admin" && pass == "admin123")
            {
                ErrorMessageAdmin.Content = "Admin login successful!";
                ErrorMessageAdmin.Foreground = System.Windows.Media.Brushes.Green;

                System.Threading.Thread.Sleep(500);
                InventoryPage inventoryPage = new InventoryPage();
                inventoryPage.Show();
                this.Close();
            }
            else
            {
                ErrorMessageAdmin.Content = "Invalid admin credentials!";
                ErrorMessageAdmin.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void BtnBackAdmin_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}