using System.Text.Json.Serialization;

namespace WageTrackerApplication.Dtos.OwnedTypes;

public class DailyBusinessTripDetail
{
    [JsonPropertyName("providedBreakfast")]
    public bool ProvidedBreakfast { get; set; }

    [JsonPropertyName("providedLunch")]
    public bool ProvidedLunch { get; set; }

    [JsonPropertyName("providedDinner")]
    public bool ProvidedDinner { get; set; }

    [JsonPropertyName("hasOvernightStay")]
    public bool HasOvernightStay { get; set; }

    [JsonPropertyName("actualAccommodationCostThisDay")]
    public decimal? ActualAccommodationCostThisDay { get; set; }
}