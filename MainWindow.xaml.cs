using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnUserLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginUser loginUser = new LoginUser();
            loginUser.Show();
            this.Close();
        }

        private void BtnAdminLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginAdmin loginAdmin = new LoginAdmin();
            loginAdmin.Show();
            this.Close();
        }

        private void BtnAboutUs_Click(object sender, RoutedEventArgs e)
        {
            AboutUs aboutUs = new AboutUs();
            aboutUs.Show();
            this.Close();
        }
    }
}