using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace DekstopWPF.Views
{
    public partial class ShipmentsView : UserControl
    {
        private readonly HttpClient httpClient;
        private readonly ShipmentViewModel viewModel;

        public ShipmentsView()
        {
            InitializeComponent();
            httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5015/") };
            viewModel = new ShipmentViewModel { IsAdmin = App.UserRole == 1 };
            DataContext = viewModel;

            Loaded += async (s, e) =>
            {
                try
                {
                    await LoadShipmentsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        private string GetToken()
        {
            return App.AuthToken;
        }

        private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, object content = null)
        {
            var request = new HttpRequestMessage(method, url);
            var token = GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (content != null)
            {
                var jsonData = JsonSerializer.Serialize(content);
                request.Content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            }

            return request;
        }

        private async Task HandleHttpResponse(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string errorMessage = "An error occurred while processing the request.";
                if (response.Content != null)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errorObj = JsonSerializer.Deserialize<ErrorResponse>(errorContent);

                        if (errorObj != null && errorObj.Error != null)
                        {
                            errorMessage = errorObj.Error;
                        }
                        else
                        {
                            errorMessage = errorContent;
                        }

                    }
                    catch (JsonException ex)
                    {
                        errorMessage = errorContent;
                    }
                    catch (Exception ex)
                    {
                        errorMessage = errorContent;
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
                    response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show(errorMessage, "API Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task LoadShipmentsAsync()
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var url = viewModel.SearchId.HasValue ? $"api/Shipments/{viewModel.SearchId.Value}" : "api/Shipments";
                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    await HandleHttpResponse(response);
                    return;
                }

                List<ShipmentItem> shipments;
                if (viewModel.SearchId.HasValue)
                {
                    var shipment = JsonSerializer.Deserialize<ShipmentItem>(content, options);
                    shipments = shipment != null ? new List<ShipmentItem> { shipment } : new List<ShipmentItem>();
                }
                else
                {
                    shipments = JsonSerializer.Deserialize<List<ShipmentItem>>(content, options);
                    if (shipments == null)
                    {
                        shipments = new List<ShipmentItem>();
                    }
                }

                List<ShipmentStatsItem> statsData = new List<ShipmentStatsItem>();
                if (!viewModel.SearchId.HasValue)
                {
                    var statsRequest = CreateAuthorizedRequest(HttpMethod.Get, "api/Shipments/stats/last-month");
                    var statsResponse = await httpClient.SendAsync(statsRequest);
                    var statsContent = await statsResponse.Content.ReadAsStringAsync();

                    if (!statsResponse.IsSuccessStatusCode)
                    {
                        await HandleHttpResponse(statsResponse);
                        return;
                    }

                    statsData = JsonSerializer.Deserialize<List<ShipmentStatsItem>>(statsContent, options);
                    if (statsData == null)
                    {
                        statsData = new List<ShipmentStatsItem>();
                    }
                }

                viewModel.UpdateShipments(shipments, statsData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var searchTextBox = SearchIdTextBox;
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                await LoadShipmentsAsync();
                return;
            }

            if (!int.TryParse(searchTextBox.Text, out int searchId))
            {
                MessageBox.Show("Enter an integer number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (searchId < 1 || searchId > int.MaxValue)
            {
                MessageBox.Show($"Shipment ID must be between 1 and {int.MaxValue}.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.SearchId = searchId;
            await LoadShipmentsAsync();
        }

        private async void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var model = new ShipmentItem
                {
                    LockerId = viewModel.NewLockerId,
                    CustomerEmail = viewModel.NewCustomerEmail,
                    Type = viewModel.NewType,
                    Price = viewModel.NewPrice
                };
                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Shipments", model);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error creating shipment.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var shipment = button?.DataContext as ShipmentItem;
            if (shipment == null)
            {
                return;
            }

            var row = DataGridRow.GetRowContainingElement(button);
            if (row == null) return;

            var lockerIdCell = ShipmentsDataGrid.Columns[1].GetCellContent(row) as TextBox;
            var emailCell = ShipmentsDataGrid.Columns[2].GetCellContent(row) as TextBox;
            var priceCell = ShipmentsDataGrid.Columns[6].GetCellContent(row) as TextBox;

            if (lockerIdCell != null && Validation.GetHasError(lockerIdCell))
            {
                MessageBox.Show("Correct Locker ID validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (emailCell != null && Validation.GetHasError(emailCell))
            {
                MessageBox.Show("Correct email validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (priceCell != null && Validation.GetHasError(priceCell))
            {
                MessageBox.Show("Correct price validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var payload = new
                {
                    id = shipment.Id,
                    lockerId = shipment.LockerId,
                    customerEmail = shipment.CustomerEmail,
                    type = shipment.Type,
                    price = shipment.Price
                };
                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Shipments/{shipment.Id}", payload);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error updating shipment.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var shipment = button?.DataContext as ShipmentItem;
            if (shipment == null)
            {
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this shipment?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Shipments/{shipment.Id}");
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error deleting shipment.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void PickUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var shipment = button?.DataContext as ShipmentItem;
            if (shipment == null)
            {
                return;
            }

            if (MessageBox.Show("Are you sure you want to pick up this shipment?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Post, $"api/Shipments/pick-up/{shipment.Id}");
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error performing 'Pick Up' action.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class ShipmentViewModel : INotifyPropertyChanged
    {
        private List<ShipmentItem> shipments = new List<ShipmentItem>();
        private List<ShipmentStatsItem> statsData = new List<ShipmentStatsItem>();
        private int? searchId;
        private int newLockerId;
        private string newCustomerEmail;
        private int newType;
        private double newPrice;
        private bool isAdmin;

        public List<ShipmentItem> Shipments
        {
            get
            {
                return shipments;
            }
            set
            {
                shipments = value;
                OnPropertyChanged(nameof(Shipments));
            }
        }

        public List<ShipmentStatsItem> StatsData
        {
            get
            {
                return statsData;
            }
            set
            {
                statsData = value;
                OnPropertyChanged(nameof(StatsData));
                OnPropertyChanged(nameof(HasStatsData));
            }
        }

        public bool HasStatsData
        {
            get
            {
                return statsData != null && statsData.Count > 0;
            }
        }

        public int? SearchId
        {
            get
            {
                return searchId;
            }
            set
            {
                if (value.HasValue && (value < 1 || value > int.MaxValue))
                {
                    OnPropertyChanged(nameof(SearchId));
                    return;
                }
                searchId = value;
                OnPropertyChanged(nameof(SearchId));
            }
        }

        public int NewLockerId
        {
            get
            {
                return newLockerId;
            }
            set
            {
                newLockerId = value;
                OnPropertyChanged(nameof(NewLockerId));
            }
        }

        public string NewCustomerEmail
        {
            get
            {
                return newCustomerEmail;
            }
            set
            {
                newCustomerEmail = value;
                OnPropertyChanged(nameof(NewCustomerEmail));
            }
        }

        public int NewType
        {
            get
            {
                return newType;
            }
            set
            {
                newType = value;
                OnPropertyChanged(nameof(NewType));
            }
        }

        public double NewPrice
        {
            get
            {
                return newPrice;
            }
            set
            {
                newPrice = value;
                OnPropertyChanged(nameof(NewPrice));
            }
        }

        public bool IsAdmin
        {
            get
            {
                return isAdmin;
            }
            set
            {
                isAdmin = value;
                OnPropertyChanged(nameof(IsAdmin));
            }
        }

        public void UpdateShipments(List<ShipmentItem> shipments, List<ShipmentStatsItem> statsData)
        {
            foreach (var shipment in shipments)
            {
                shipment.IsAdmin = IsAdmin;
            }
            Shipments = shipments;
            StatsData = statsData;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ShipmentItem
    {
        public int Id { get; set; }
        public int LockerId { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public int Type { get; set; }
        public double Price { get; set; }
        public bool IsAdmin { get; set; }
        public string PickedUpAtDisplay
        {
            get
            {
                if (PickedUpAt.HasValue)
                {
                    return PickedUpAt.Value.ToString("g");
                }
                return "-";
            }
        }
    }

    public class ShipmentStatsItem
    {
        public int LockerId { get; set; }
        public int SentCount { get; set; }
        public int PickedUpCount { get; set; }
    }
}