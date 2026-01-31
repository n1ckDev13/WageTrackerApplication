using WageTrackerApplication.DTOs.RequestDTOs;
using WageTrackerApplication.DTOs.ResponseDTOs;

namespace TestLibrary;

public interface IApiClientTest
{
    Task<AuthTokenDto> LoginUserAsync(UserCredentialsLoginDto userCredentialsLogin);
}