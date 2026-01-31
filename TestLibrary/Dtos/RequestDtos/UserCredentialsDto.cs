using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.RequestDTOs;

public class UserCredentialsDto
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = String.Empty;
    
    [JsonPropertyName("password")]
    public string Password { get; set; } = String.Empty;
}