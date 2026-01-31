using WageTrackerApplication.DTOs.RequestDTOs;
using WageTrackerApplication.DTOs.ResponseDTOs;
using RestSharp;

namespace TestLibrary;

public class ApiClientTest : IApiClientTest
{
    private readonly RestClient _restClient;
    private const string BaseUrl = "http://localhost:5292/api";

    public ApiClientTest()
    {
        _restClient = new RestClient(BaseUrl);
    }

    public async Task<AuthTokenDto> LoginUserAsync(UserCredentialsLoginDto userCredentialsLogin)
    {
        var endpoint = "identity/login";
        var request = new RestRequest(endpoint, Method.Post);
        request.AddJsonBody(userCredentialsLogin);

        var response = await _restClient.ExecuteAsync<AuthTokenDto>(request);

        if (!response.IsSuccessful || response.Data is null)
            throw new Exception($"API call failed: {response.ErrorMessage ?? response.StatusDescription}");

        return response.Data!;
    }
}