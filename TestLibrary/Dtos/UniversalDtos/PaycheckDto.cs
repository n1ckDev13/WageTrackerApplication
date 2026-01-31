using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class PaycheckDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("employmentContractId")]
    public int EmploymentContractId { get; set; }

    [JsonPropertyName("paymentDate")]
    public DateOnly PaymentDate { get; set; }  

    [JsonPropertyName("grossAmount")]
    public decimal GrossAmount { get; set; }

    [JsonPropertyName("netAmount")]
    public decimal NetAmount { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }  

    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; set; } 
}