using System.Text.Json;

namespace FrontendWeb.Middleware
{
    public class AuthorizationCheckMiddleware
    {
        private readonly RequestDelegate reqDel;
        private readonly HttpClient httpClient;

        public AuthorizationCheckMiddleware(RequestDelegate requestDelegate, IHttpClientFactory httpClientFactory)
        {
            reqDel = requestDelegate;
            httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = new Uri("http://localhost:5015/");
        }

        public async Task Invoke(HttpContext context)
        {
            var token = context.Request.Cookies["authToken"];
            int userRole = -1;

            if (!string.IsNullOrEmpty(token))
            {
                var request = new HttpRequestMessage(HttpMethod.Get, "api/Auth/get_my_role");
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                try
                {
                    var response = await httpClient.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("role", out var roleElement))
                        {
                            userRole = roleElement.GetInt32();
                        }
                    }
                }
                catch
                {
                    userRole = -1;
                }
            }

            context.Items["UserRole"] = userRole;

            await reqDel(context);
        }
    }
}
