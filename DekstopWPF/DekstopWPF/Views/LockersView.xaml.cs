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
    public partial class LockersView : UserControl
    {
        private readonly HttpClient httpClient;
        private readonly LockerViewModel viewModel;

        public LockersView()
        {
            InitializeComponent();
            httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5015/") };
            viewModel = new LockerViewModel { IsAdmin = App.UserRole == 1 };
            DataContext = viewModel;

            Loaded += async (s, e) =>
            {
                try
                {
                    await LoadLockersAsync();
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
                        errorMessage = $"{errorContent}";
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"{errorContent}";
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

        private async Task LoadLockersAsync()
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var url = viewModel.SearchId.HasValue ? $"api/Lockers/{viewModel.SearchId.Value}" : "api/Lockers";
                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    await HandleHttpResponse(response);
                    return;
                }

                List<LockerItem> lockers;
                if (viewModel.SearchId.HasValue)
                {
                    var locker = JsonSerializer.Deserialize<LockerItem>(content, options);
                    lockers = locker != null ? new List<LockerItem> { locker } : new List<LockerItem>();
                }
                else
                {
                    lockers = JsonSerializer.Deserialize<List<LockerItem>>(content, options);
                    if (lockers == null)
                    {
                        lockers = new List<LockerItem>();
                    }
                }

                if (viewModel.HistoryLockerId.HasValue)
                {
                    var historyRequest = CreateAuthorizedRequest(HttpMethod.Get, $"api/Lockers/state-history/{viewModel.HistoryLockerId}");
                    var historyResponse = await httpClient.SendAsync(historyRequest);
                    var historyContent = await historyResponse.Content.ReadAsStringAsync();

                    if (!historyResponse.IsSuccessStatusCode)
                    {
                        await HandleHttpResponse(historyResponse);
                        return;
                    }

                    var historyData = JsonSerializer.Deserialize<List<LockerHistory>>(historyContent, options);
                    if (historyData == null)
                    {
                        historyData = new List<LockerHistory>();
                    }
                    viewModel.UpdateLockers(lockers, historyData, viewModel.HistoryLockerId.Value);
                }
                else
                {
                    viewModel.UpdateLockers(lockers, new List<LockerHistory>(), null);
                }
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
                await LoadLockersAsync();
                return;
            }

            if (!int.TryParse(searchTextBox.Text, out int searchId))
            {
                MessageBox.Show("Enter an integer number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (searchId < 1 || searchId > int.MaxValue)
            {
                MessageBox.Show($"Locker ID must be between 1 and {int.MaxValue}.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            viewModel.SearchId = searchId;
            await LoadLockersAsync();
        }

        private async void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (viewModel.NewBoxId < 1 || viewModel.NewBoxId > int.MaxValue)
            {
                MessageBox.Show($"Box ID must be between 1 and {int.MaxValue}.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var model = new LockerItem { BoxId = viewModel.NewBoxId, State = viewModel.NewState };
                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Lockers", model);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadLockersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error creating locker.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var locker = button?.DataContext as LockerItem;
            if (locker == null)
            {
                return;
            }

            if (locker.BoxId < 1 || locker.BoxId > int.MaxValue)
            {
                MessageBox.Show($"Box ID must be between 1 and {int.MaxValue}.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var payload = new { boxId = locker.BoxId, state = locker.State };
                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Lockers/{locker.Id}", payload);
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadLockersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error updating locker.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var locker = button?.DataContext as LockerItem;
            if (locker == null)
            {
                return;
            }

            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Lockers/{locker.Id}");
                var response = await httpClient.SendAsync(request);
                await HandleHttpResponse(response);
                await LoadLockersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error deleting locker.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ShowHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var locker = button?.DataContext as LockerItem;
            if (locker == null)
            {
                return;
            }

            viewModel.HistoryLockerId = locker.Id;
            await LoadLockersAsync();
        }
    }

    public class LockerViewModel : INotifyPropertyChanged
    {
        private List<LockerItem> lockers = new List<LockerItem>();
        private int? searchId;
        private int? historyLockerId;
        private int newBoxId;
        private int newState;
        private bool isAdmin;

        public List<LockerItem> Lockers
        {
            get
            {
                return lockers;
            }
            set
            {
                lockers = value;
                OnPropertyChanged(nameof(Lockers));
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

        public int? HistoryLockerId
        {
            get
            {
                return historyLockerId;
            }
            set
            {
                historyLockerId = value;
                OnPropertyChanged(nameof(HistoryLockerId));
            }
        }

        public int NewBoxId
        {
            get
            {
                return newBoxId;
            }
            set
            {
                if (value < 1 || value > int.MaxValue)
                {
                    OnPropertyChanged(nameof(NewBoxId));
                    return;
                }
                newBoxId = value;
                OnPropertyChanged(nameof(NewBoxId));
            }
        }

        public int NewState
        {
            get
            {
                return newState;
            }
            set
            {
                newState = value;
                OnPropertyChanged(nameof(NewState));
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

        public void UpdateLockers(List<LockerItem> lockers, List<LockerHistory> historyData, int? historyLockerId)
        {
            foreach (var locker in lockers)
            {
                locker.IsAdmin = IsAdmin;
                locker.IsNotAdmin = !IsAdmin;
                locker.HistoryData = historyLockerId == locker.Id ? historyData : new List<LockerHistory>();
                locker.HasHistory = historyLockerId == locker.Id && historyData.Any();
            }
            Lockers = lockers;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class LockerItem
    {
        public int Id { get; set; }
        public int BoxId { get; set; }
        public int State { get; set; }
        public List<LockerHistory> HistoryData { get; set; } = new List<LockerHistory>();
        public bool HasHistory { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsNotAdmin { get; set; }
        public string StateDisplay
        {
            get
            {
                switch (State)
                {
                    case 0:
                        return "Empty";
                    case 1:
                        return "Awaiting Pickup";
                    case 2:
                        return "Awaiting Dispatch";
                    case 3:
                        return "Broken";
                    default:
                        return "Unknown";
                }
            }
        }
    }

    public class LockerHistory
    {
        public int State { get; set; }
        public string ChangedAt { get; set; }
        public string StateDisplay
        {
            get
            {
                switch (State)
                {
                    case 0:
                        return "Empty";
                    case 1:
                        return "ToPickUp";
                    case 2:
                        return "ToSend";
                    case 3:
                        return "Faulty";
                    default:
                        return "Unknown";
                }
            }
        }
    }

    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ErrorResponse
    {
        public string Error { get; set; }
    }
}