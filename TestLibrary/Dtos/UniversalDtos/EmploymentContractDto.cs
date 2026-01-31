using System.Text.Json.Serialization;
using WageTrackerApplication.Dtos.Enums;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class EmploymentContractDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("workplaceId")]
    public int WorkplaceId { get; set; }
    
    [JsonPropertyName("contractType")]
    public ContractType ContractType { get; set; }

    [JsonPropertyName("employmentLevel")]
    public int EmploymentLevel { get; set; }

    [JsonPropertyName("hourlyRate")]
    public decimal HourlyRate { get; set; }
    
    [JsonPropertyName("paymentDay")]
    public int? PaymentDay { get; set; }

    [JsonPropertyName("paymentFrequency")]
    public int PaymentFrequency { get; set; }
    
    [JsonPropertyName("startDateTime")]
    public DateTimeOffset StartDateTime { get; set; }

    [JsonPropertyName("endDateTime")]
    public DateTimeOffset? EndDateTime { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }
}

