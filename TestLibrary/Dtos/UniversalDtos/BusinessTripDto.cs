using System.Text.Json.Serialization;
using WageTrackerApplication.Dtos.Enums;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class BusinessTripDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("employmentContractId")]
    public int EmploymentContractId { get; set; }

    [JsonPropertyName("startDateTime")]
    public DateTimeOffset StartDateTime { get; set; }

    [JsonPropertyName("endDateTime")]
    public DateTimeOffset? EndDateTime { get; set; }

    [JsonPropertyName("tripType")]
    public BusinessTripType TripType { get; set; }

    [JsonPropertyName("destinationCountry")]
    public string DestinationCountry { get; set; } = string.Empty;

    [JsonPropertyName("accommodationType")]
    public AccommodationType AccommodationType { get; set; }

    [JsonPropertyName("transportType")]
    public TransportType TransportType { get; set; }

    [JsonPropertyName("kilometersDriven")]
    public decimal? KilometersDriven { get; set; }

    [JsonPropertyName("carEngineCapacity")]
    public int? CarEngineCapacity { get; set; }

    [JsonPropertyName("actualTransportCost")]
    public decimal? ActualTransportCost { get; set; }

    [JsonPropertyName("useLocalTransportAllowance")]
    public bool UseLocalTransportAllowance { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}





