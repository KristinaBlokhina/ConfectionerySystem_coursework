using System.Windows;
using System.Windows.Controls;

namespace ConfectionerySystem.WpfClient
{
    public partial class StatusDialog : Window
    {
        public string NewStatus { get; private set; } = string.Empty;

        public StatusDialog(string currentStatus)
        {
            InitializeComponent();
            
            foreach (ComboBoxItem item in CmbStatus.Items)
            {
                if (item.Content.ToString() == currentStatus)
                {
                    CmbStatus.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStatus.SelectedItem != null)
            {
                NewStatus = (CmbStatus.SelectedItem as ComboBoxItem)!.Content.ToString()!;
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}