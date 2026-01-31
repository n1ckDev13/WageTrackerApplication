using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.RequestDTOs;

public class UpdateUserDetailsDto
{
    [JsonPropertyName("firstName")]
    public string FirstName { get; set; } = String.Empty;
    
    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = String.Empty;
    
    [JsonPropertyName("dateOfBirth")]
    public string DateOfBirth { get; set; } = String.Empty;

    [JsonPropertyName("isStudent")]
    public bool IsStudent {get; set;} = false;
    
    [JsonPropertyName("disabilityLevel")]
    public int DisabilityLevel { get; set; }
}