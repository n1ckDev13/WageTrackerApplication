namespace WageTrackerApplication.DTOs.RequestDTOs;

public class UserCredentialsLoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? TwoFactorCode { get; set; }   
    public string? TwoFactorRecoveryCode { get; set; } 
}