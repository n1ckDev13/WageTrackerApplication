using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.ResponseDTOs;

public class UserAnnualTaxRateDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("year")]
    public int Year { get; set; }
    
    [JsonPropertyName("pensionRate")]
    public decimal PensionRate { get; set; }
    
    [JsonPropertyName("disabilityRate")]
    public decimal DisabilityRate { get; set; }
    
    [JsonPropertyName("sicknessRate")]
    public decimal SicknessRate { get; set; }
    
    [JsonPropertyName("healthRate")]
    public decimal HealthRate { get; set; }
    
    [JsonPropertyName("taxFreeAmount")]
    public decimal TaxFreeAmount { get; set; }
    
    [JsonPropertyName("taxThreshold")]
    public decimal TaxThreshold { get; set; }
    
    [JsonPropertyName("lowerTaxRate")]
    public decimal LowerTaxRate { get; set; }
    
    [JsonPropertyName("higherTaxRate")]
    public decimal HigherTaxRate { get; set; }
    
    [JsonPropertyName("standardTaxDeductionMonthly")]
    public decimal StandardTaxDeductionMonthly { get; set; }
    
    [JsonPropertyName("youngPersonTaxReliefLimit")]
    public decimal YoungPersonTaxReliefLimit { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}