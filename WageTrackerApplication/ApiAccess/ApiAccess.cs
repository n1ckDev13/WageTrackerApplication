using WageTrackerApplication.DTOs.ResponseDTOs;

namespace WageTrackerApplication.ApiAccess;

public class ApiAccess : IApiAccess
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";
    private const string TokenExpirationKey = "token_expiration";
    
    public async Task SaveTokenAsync(AuthTokenDto authToken)
    {
        if(authToken is null)
            throw new ArgumentNullException(nameof(authToken));
        
        await SecureStorage.SetAsync(AccessTokenKey, authToken.AccessToken);
        await SecureStorage.SetAsync(RefreshTokenKey, authToken.RefreshToken);
        
        var expirationTime = DateTime.UtcNow.AddSeconds(authToken.ExpiresIn);
        await SecureStorage.SetAsync(TokenExpirationKey, expirationTime.ToString("o"));
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        return await SecureStorage.GetAsync(AccessTokenKey);
    }

    public async Task<string?> GetRefreshTokenAsync()
    {
        return await SecureStorage.GetAsync(RefreshTokenKey);
    }

    public async Task<bool> IsAccessTokenValidAsync()
    {
        var expirationStr = await SecureStorage.GetAsync(TokenExpirationKey);
        
        if (string.IsNullOrWhiteSpace(expirationStr)) 
            return false;

        if (!DateTimeOffset.TryParse(
                expirationStr,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out var expiration))
        {
            return false;
        }

        return DateTimeOffset.UtcNow < expiration;
    }

    public Task ClearTokensAsync()
    {
        SecureStorage.Remove(AccessTokenKey);
        SecureStorage.Remove(RefreshTokenKey);
        SecureStorage.Remove(TokenExpirationKey);
        return Task.CompletedTask;
    }
}