using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace DekstopWPF
{
    public partial class App : Application
    {
        public static string AuthToken { get; private set; }
        public static int UserRole { get; set; } = 1;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri("http://localhost:5015/") })
                {
                    var loginData = new { email = "usera@usera.usera", password = "User123!" };
                    var jsonData = JsonSerializer.Serialize(loginData);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("api/Auth/login", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var tokenResponse = JsonSerializer.Deserialize<AuthResponse>(responseContent);
                        AuthToken = tokenResponse?.token;
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                return;
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
        }

        private class AuthResponse
        {
            public string token { get; set; }
        }
    }
}