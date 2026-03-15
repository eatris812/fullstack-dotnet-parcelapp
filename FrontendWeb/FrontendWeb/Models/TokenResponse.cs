using System.Text.Json.Serialization;

namespace FrontendWeb.Models
{
    public class TokenResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }
    }

}
