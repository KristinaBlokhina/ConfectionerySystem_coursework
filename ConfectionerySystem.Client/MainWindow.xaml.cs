using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ConfectionerySystem.WpfClient
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient;
        private const string API_BASE_URL = "http://localhost:5192/api/";
        private Order? _selectedOrder;

        public MainWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(API_BASE_URL);
            StatusText.Text = "Готово. API: " + API_BASE_URL;
        }

        private async void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Завантаження клієнтів...";
                var response = await _httpClient.GetAsync("clients");
                if (response.IsSuccessStatusCode)
                {
                    var clients = await response.Content.ReadFromJsonAsync<List<Client>>();
                    DataGrid.ItemsSource = clients;
                    StatusText.Text = $"Завантажено {clients?.Count ?? 0} клієнтів";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async void BtnDesserts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Завантаження десертів...";
                var response = await _httpClient.GetAsync("desserts");
                if (response.IsSuccessStatusCode)
                {
                    var desserts = await response.Content.ReadFromJsonAsync<List<Dessert>>();
                    DataGrid.ItemsSource = desserts;
                    StatusText.Text = $"Завантажено {desserts?.Count ?? 0} десертів";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Завантаження замовлень...";
                var response = await _httpClient.GetAsync("orders");
                if (response.IsSuccessStatusCode)
                {
                    var orders = await response.Content.ReadFromJsonAsync<List<Order>>();
                    DataGrid.ItemsSource = orders;
                    StatusText.Text = $"Завантажено {orders?.Count ?? 0} замовлень";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async void BtnNewOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrderDialog(_httpClient);
            dialog.Owner = this;
            var result = dialog.ShowDialog();
            
            if (result == true)
            {
                await LoadOrdersAsync();
                StatusText.Text = "Замовлення створено!";
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("orders");
                if (response.IsSuccessStatusCode)
                {
                    var orders = await response.Content.ReadFromJsonAsync<List<Order>>();
                    DataGrid.ItemsSource = orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async Task LoadDessertsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("desserts");
                if (response.IsSuccessStatusCode)
                {
                    var desserts = await response.Content.ReadFromJsonAsync<List<Dessert>>();
                    DataGrid.ItemsSource = desserts;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = DataGrid.SelectedItem;
            
            if (selectedItem is Order selectedOrder)
            {
                _selectedOrder = selectedOrder;
                BtnChangeStatus.IsEnabled = true;
                BtnAddPayment.IsEnabled = true;
                BtnDelete.IsEnabled = true;
                TxtOrderInfo.Text = $"Замовлення #{_selectedOrder.Id} | Статус: {_selectedOrder.Status} | Сума: {_selectedOrder.TotalAmount:C} | Оплачено: {_selectedOrder.PaidAmount:C}";
            }
            else if (selectedItem is Dessert)
            {
                _selectedOrder = null;
                BtnChangeStatus.IsEnabled = false;
                BtnAddPayment.IsEnabled = false;
                BtnDelete.IsEnabled = true;
                TxtOrderInfo.Text = "Вибрано десерт. Натисніть 'Видалити' для видалення.";
            }
            else if (selectedItem is Client)
            {
                _selectedOrder = null;
                BtnChangeStatus.IsEnabled = false;
                BtnAddPayment.IsEnabled = false;
                BtnDelete.IsEnabled = false;
                TxtOrderInfo.Text = "";
            }
            else
            {
                _selectedOrder = null;
                BtnChangeStatus.IsEnabled = false;
                BtnAddPayment.IsEnabled = false;
                BtnDelete.IsEnabled = false;
                TxtOrderInfo.Text = "";
            }
        }

        private async void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null) return;

            var dialog = new StatusDialog(_selectedOrder.Status);
            dialog.Owner = this;
            var result = dialog.ShowDialog();
            
            if (result == true)
            {
                try
                {
                    var response = await _httpClient.PutAsJsonAsync($"orders/{_selectedOrder.Id}/status", dialog.NewStatus);
                    if (response.IsSuccessStatusCode)
                    {
                        await LoadOrdersAsync();
                        StatusText.Text = "Статус оновлено!";
                    }
                    else
                    {
                        MessageBox.Show("Помилка оновлення статусу");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка: {ex.Message}");
                }
            }
        }

        private async void BtnAddPayment_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null) return;

            var remaining = _selectedOrder.TotalAmount - _selectedOrder.PaidAmount;
            var dialog = new PaymentDialog(remaining);
            dialog.Owner = this;
            var result = dialog.ShowDialog();
            
            if (result == true)
            {
                try
                {
                    var payment = new { amount = dialog.Amount, paymentMethod = dialog.PaymentMethod };
                    var response = await _httpClient.PostAsJsonAsync($"orders/{_selectedOrder.Id}/payment", payment);
                    if (response.IsSuccessStatusCode)
                    {
                        await LoadOrdersAsync();
                        StatusText.Text = $"Оплату {dialog.Amount:C} додано!";
                    }
                    else
                    {
                        MessageBox.Show("Помилка додавання оплати");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка: {ex.Message}");
                }
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DataGrid.SelectedItem;
            if (selectedItem == null) return;

            if (selectedItem is Order order)
            {
                var result = MessageBox.Show($"Видалити замовлення #{order.Id}?", "Підтвердження", 
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    var response = await _httpClient.DeleteAsync($"orders/{order.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        await LoadOrdersAsync();
                        StatusText.Text = "Замовлення видалено!";
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Помилка: {error}");
                    }
                }
            }
            else if (selectedItem is Dessert dessert)
            {
                var result = MessageBox.Show($"Видалити десерт '{dessert.Name}'?", "Підтвердження", 
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    var response = await _httpClient.DeleteAsync($"desserts/{dessert.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        await LoadDessertsAsync();
                        StatusText.Text = "Десерт видалено!";
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Помилка: {error}");
                    }
                }
            }
        }
    }

    // Моделі даних для WPF
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public decimal BonusPoints { get; set; }
    }

    public class Dessert
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int PreparationTimeMinutes { get; set; }
        public string Allergens { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime DesiredDeliveryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string Comment { get; set; } = string.Empty;
        public List<OrderItem> OrderItems { get; set; } = new();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int DessertId { get; set; }
        public string DessertName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; }
    }
}