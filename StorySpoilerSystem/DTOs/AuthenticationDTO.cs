using System.Text.Json.Serialization;


namespace StorySpoilerSystem.DTOs
{
    public class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
