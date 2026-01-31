using System.Text.Json.Serialization;

namespace WageTrackerApplication.Dtos.OwnedTypes;

public class PpkSettings
{
    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("employeeRate")]
    public decimal EmployeeRate { get; set; }

    [JsonPropertyName("employerRate")]
    public decimal EmployerRate { get; set; }
}