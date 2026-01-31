using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.ResponseDTOs;

public class AuthTokenDto
{
    [JsonPropertyName("tokenType")]
    public string TokenType { get; set; } = String.Empty;
    
    [JsonPropertyName("accessToken")]
    public string AccessToken { get; set; } = String.Empty;
    
    [JsonPropertyName("expiresIn")]
    public int ExpiresIn { get; set; }
    
    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; set; } = String.Empty;
}