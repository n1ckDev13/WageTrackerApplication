using System.Text.Json.Serialization;

namespace WageTrackerApplication.DTOs.UniversalDTOs;

public class UserAppSettingsDto
{
    [JsonPropertyName("pushNotificationEnabled")]
    public bool PushNotificationEnabled { get; set;  }
    
    [JsonPropertyName("pushNotificationReminderTime")]
    public TimeOnly? PushNotificationReminderTime { get; set; }
    
    [JsonPropertyName("appThemeSameAsSystem")]
    public bool AppThemeSameAsSystem { get; set; }
    
    [JsonPropertyName("darkModeEnabled")]
    public bool DarkModeEnabled { get; set; }
    
    [JsonPropertyName("darkModeEnableTime")]
    public TimeOnly? DarkModeEnableTime { get; set; }
    
    [JsonPropertyName("darkModeDisableTime")]
    public TimeOnly? DarkModeDisableTime { get; set; }
}