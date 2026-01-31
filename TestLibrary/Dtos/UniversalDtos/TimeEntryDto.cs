using System.Text.Json.Serialization;
using WageTrackerApplication.Dtos.Enums;
using WageTrackerApplication.Dtos.OwnedTypes;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class TimeEntryDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("employmentContractId")]
    public int EmploymentContractId { get; set; }

    [JsonPropertyName("entryType")]
    public string EntryType { get; set; } = null!; 

    [JsonPropertyName("startDateTime")]
    public DateTimeOffset StartDateTime { get; set; }

    [JsonPropertyName("endDateTime")]
    public DateTimeOffset EndDateTime { get; set; }

    [JsonPropertyName("textNote")]
    public string? TextNote { get; set; }

    [JsonPropertyName("hasAudioNote")]
    public bool HasAudioNote { get; set; }

    [JsonPropertyName("grossSalary")]
    public decimal GrossSalary { get; set; }

    [JsonPropertyName("netSalary")]
    public decimal NetSalary { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; set; }

    
    [JsonPropertyName("leaveType")]
    public LeaveType LeaveType { get; set; }

    [JsonPropertyName("workingDays")]
    public int? WorkingDays { get; set; }

    
    [JsonPropertyName("businessTripId")]
    public int? BusinessTripId { get; set; }

    [JsonPropertyName("dailyBusinessTripDetail")]
    public DailyBusinessTripDetail? DailyBusinessTripDetail { get; set; }
}






