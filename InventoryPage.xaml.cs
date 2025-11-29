using System;
using System.Windows;

namespace WpfApp1
{
    public partial class InventoryPage : Window
    {
        // Product prices
        private readonly double[] prices = { 899.99, 1299.99, 399.99, 249.99, 799.99 };

        public InventoryPage()
        {
            InitializeComponent();
        }

        private void BtnUpdateCart_Click(object sender, RoutedEventArgs e)
        {
            int itemCount = 0;
            double total = 0;

            // Check which products are selected
            if (chkProduct1.IsChecked == true)
            {
                itemCount++;
                total += prices[0];
            }
            if (chkProduct2.IsChecked == true)
            {
                itemCount++;
                total += prices[1];
            }
            if (chkProduct3.IsChecked == true)
            {
                itemCount++;
                total += prices[2];
            }
            if (chkProduct4.IsChecked == true)
            {
                itemCount++;
                total += prices[3];
            }
            if (chkProduct5.IsChecked == true)
            {
                itemCount++;
                total += prices[4];
            }

            // Update UI
            txtItemCount.Text = itemCount == 1 ? "1 item" : $"{itemCount} items";
            txtTotal.Text = $"${total:N2}";

            if (itemCount == 0)
            {
                lblCartMessage.Text = "No items selected";
                lblCartMessage.Foreground = System.Windows.Media.Brushes.Orange;
            }
            else
            {
                lblCartMessage.Text = "Cart updated successfully!";
                lblCartMessage.Foreground = System.Windows.Media.Brushes.Green;
            }
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            // Check if any items are selected
            bool hasItems = chkProduct1.IsChecked == true || chkProduct2.IsChecked == true ||
                           chkProduct3.IsChecked == true || chkProduct4.IsChecked == true ||
                           chkProduct5.IsChecked == true;

            if (!hasItems)
            {
                MessageBox.Show("Please select at least one product before proceeding to payment!",
                              "No Items Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Navigate to payment page
            PaymentPage paymentPage = new PaymentPage();
            paymentPage.Show();
            this.Close();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                                        "Confirm Logout",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
        }
    }
}