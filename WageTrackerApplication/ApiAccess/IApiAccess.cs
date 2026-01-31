using WageTrackerApplication.DTOs.ResponseDTOs;

namespace WageTrackerApplication.ApiAccess;

public interface IApiAccess
{
    Task SaveTokenAsync(AuthTokenDto authToken);
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task<bool> IsAccessTokenValidAsync();
    Task ClearTokensAsync();
}