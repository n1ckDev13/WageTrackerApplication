using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.RequestDTOs;

public class RefreshTokenRequestDto
{
    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; set; } = String.Empty;
}