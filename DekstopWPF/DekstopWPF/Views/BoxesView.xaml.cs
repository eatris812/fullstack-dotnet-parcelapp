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
    public partial class BoxesView : UserControl
    {
        private readonly HttpClient httpClient;
        private readonly BoxViewModel viewModel;

        public BoxesView()
        {
            InitializeComponent();
            httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5015/") };
            viewModel = new BoxViewModel { IsAdmin = App.UserRole == 1 };
            DataContext = viewModel;

            Loaded += async (s, e) =>
            {
                try
                {
                    await LoadBoxesAsync();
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

        private async Task LoadBoxesAsync()
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var url = viewModel.SearchId.HasValue ? $"api/Boxes/{viewModel.SearchId.Value}" : "api/Boxes";
                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    await HandleHttpResponse(response);
                    return;
                }

                List<BoxItem> boxes;
                if (viewModel.SearchId.HasValue)
                {
                    var box = JsonSerializer.Deserialize<BoxItem>(content, options);
                    boxes = box != null ? new List<BoxItem> { box } : new List<BoxItem>();
                }
                else
                {
                    boxes = JsonSerializer.Deserialize<List<BoxItem>>(content, options);
                    if (boxes == null)
                    {
                        boxes = new List<BoxItem>();
                    }
                }

                viewModel.UpdateBoxes(boxes);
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
                await LoadBoxesAsync();
                return;
            }

            if (!int.TryParse(searchTextBox.Text, out int searchId))
            {
                MessageBox.Show("Enter an integer number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (searchId < 1 || searchId > int.MaxValue)
            {
                MessageBox.Show($"Box ID must be between 1 and {int.MaxValue}.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.SearchId = searchId;
            await LoadBoxesAsync();
        }

        private async void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var model = new BoxItem
                {
                    Name = viewModel.NewName,
                    Latitude = viewModel.NewLatitude,
                    Longitude = viewModel.NewLongitude
                };
                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Boxes", model);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadBoxesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error creating box.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var box = button?.DataContext as BoxItem;
            if (box == null)
            {
                return;
            }

            var row = System.Windows.Controls.DataGridRow.GetRowContainingElement(button);
            if (row == null) return;

            var nameCell = BoxesDataGrid.Columns[1].GetCellContent(row) as TextBox;
            var latitudeCell = BoxesDataGrid.Columns[2].GetCellContent(row) as TextBox;
            var longitudeCell = BoxesDataGrid.Columns[3].GetCellContent(row) as TextBox;

            if (nameCell != null && Validation.GetHasError(nameCell))
            {
                MessageBox.Show("Correct name validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (latitudeCell != null && Validation.GetHasError(latitudeCell))
            {
                MessageBox.Show("Correct latitude validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (longitudeCell != null && Validation.GetHasError(longitudeCell))
            {
                MessageBox.Show("Correct longitude validation errors.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var payload = new { id = box.Id, name = box.Name, latitude = box.Latitude, longitude = box.Longitude };
                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Boxes/{box.Id}", payload);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadBoxesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error updating box.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var box = button?.DataContext as BoxItem;
            if (box == null)
            {
                return;
            }

            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Boxes/{box.Id}");
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadBoxesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error deleting box.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class BoxViewModel : INotifyPropertyChanged
    {
        private List<BoxItem> boxes = new List<BoxItem>();
        private int? searchId;
        private string newName;
        private double newLatitude;
        private double newLongitude;
        private bool isAdmin;

        public List<BoxItem> Boxes
        {
            get
            {
                return boxes;
            }
            set
            {
                boxes = value;
                OnPropertyChanged(nameof(Boxes));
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

        public string NewName
        {
            get
            {
                return newName;
            }
            set
            {
                newName = value;
                OnPropertyChanged(nameof(NewName));
            }
        }

        public double NewLatitude
        {
            get
            {
                return newLatitude;
            }
            set
            {
                newLatitude = value;
                OnPropertyChanged(nameof(NewLatitude));
            }
        }

        public double NewLongitude
        {
            get
            {
                return newLongitude;
            }
            set
            {
                newLongitude = value;
                OnPropertyChanged(nameof(NewLongitude));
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

        public void UpdateBoxes(List<BoxItem> boxes)
        {
            foreach (var box in boxes)
            {
                box.IsAdmin = IsAdmin;
            }
            Boxes = boxes;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class BoxItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsAdmin { get; set; }
    }
}