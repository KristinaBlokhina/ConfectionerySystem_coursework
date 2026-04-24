using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ConfectionerySystem.WpfClient
{
    public partial class OrderDialog : Window
    {
        private readonly HttpClient _httpClient;
        private List<Client> _clients = new();

        public OrderDialog(HttpClient httpClient)
        {
            InitializeComponent();
            _httpClient = httpClient;
            Loaded += async (s, e) => await LoadClients();
            DpDeliveryDate.SelectedDate = DateTime.Now.AddDays(1);
        }

        private async Task LoadClients()
        {
            try
            {
                var response = await _httpClient.GetAsync("clients");
                if (response.IsSuccessStatusCode)
                {
                    _clients = await response.Content.ReadFromJsonAsync<List<Client>>() ?? new();
                    CmbClients.ItemsSource = _clients;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (CmbClients.SelectedItem == null)
            {
                MessageBox.Show("Виберіть клієнта!");
                return;
            }

            var selectedClient = CmbClients.SelectedItem as Client;
            
            var order = new
            {
                clientId = selectedClient?.Id ?? 0,
                desiredDeliveryDate = DpDeliveryDate.SelectedDate,
                comment = TxtComment.Text
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("orders", order);
                if (response.IsSuccessStatusCode)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Помилка: {error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}