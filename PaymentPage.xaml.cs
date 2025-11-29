using System;
using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;

namespace WpfApp1
{
    public partial class PaymentPage : Window
    {
        public PaymentPage()
        {
            InitializeComponent();
        }

        private void TxtCardNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Only allow numbers
            e.Handled = !IsTextNumeric(e.Text);
        }

        private bool IsTextNumeric(string text)
        {
            Regex regex = new Regex("[^0-9]+");
            return !regex.IsMatch(text);
        }

        private void BtnConfirmPayment_Click(object sender, RoutedEventArgs e)
        {
            // Validate all fields
            if (string.IsNullOrWhiteSpace(txtCardName.Text))
            {
                lblPaymentMessage.Content = "Please enter cardholder name";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCardNumber.Text) || txtCardNumber.Text.Length < 13)
            {
                lblPaymentMessage.Content = "Please enter a valid card number";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtExpiry.Text))
            {
                lblPaymentMessage.Content = "Please enter expiry date (MM/YY)";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCVV.Text) || txtCVV.Text.Length < 3)
            {
                lblPaymentMessage.Content = "Please enter a valid CVV";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                lblPaymentMessage.Content = "Please enter billing address";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                lblPaymentMessage.Content = "Please enter city";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPostalCode.Text))
            {
                lblPaymentMessage.Content = "Please enter postal code";
                lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Show success message
            lblPaymentMessage.Content = "Payment processed successfully!";
            lblPaymentMessage.Foreground = System.Windows.Media.Brushes.Green;

            // Show success message box
            MessageBox.Show(
                "Payment Successful!\n\n" +
                "Transaction ID: " + GenerateTransactionId() + "\n" +
                "Amount: $1,704.98\n\n" +
                "Thank you for your purchase!\n" +
                "A confirmation email has been sent.",
                "Payment Confirmed",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            // Return to main window
            System.Threading.Thread.Sleep(500);
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to go back?\nYour payment information will not be saved.",
                "Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                InventoryPage inventoryPage = new InventoryPage();
                inventoryPage.Show();
                this.Close();
            }
        }

        private string GenerateTransactionId()
        {
            Random random = new Random();
            return $"TXN{DateTime.Now:yyyyMMdd}{random.Next(10000, 99999)}";
        }
    }
}