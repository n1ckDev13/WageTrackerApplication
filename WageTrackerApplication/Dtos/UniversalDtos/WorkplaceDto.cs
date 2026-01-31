using System.Text.Json.Serialization;
using WageTrackerApplication.Dtos.OwnedTypes;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class WorkplaceDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("baseHourlyRate")]
    public decimal BaseHourlyRate { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("ppkSettings")]
    public PpkSettings? PpkSettings { get; set; }
}

