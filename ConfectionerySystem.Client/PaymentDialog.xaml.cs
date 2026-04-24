using System;
using System.Windows;

namespace ConfectionerySystem.WpfClient
{
    public partial class PaymentDialog : Window
    {
        public decimal Amount { get; private set; }
        public string PaymentMethod { get; private set; } = string.Empty;

        public PaymentDialog(decimal remaining)
        {
            InitializeComponent();
            TxtAmount.Text = remaining.ToString("F2");
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(TxtAmount.Text, out decimal amount) && amount > 0)
            {
                Amount = amount;
                PaymentMethod = (CmbMethod.SelectedItem as System.Windows.Controls.ComboBoxItem)!.Content.ToString()!;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Введіть коректну суму!");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}