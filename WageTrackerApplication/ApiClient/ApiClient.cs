using RestSharp;
using WageTrackerApplication.ApiAccess;
using WageTrackerApplication.ApiAccess.Exceptions;
using WageTrackerApplication.DTOs.RequestDTOs;
using WageTrackerApplication.DTOs.ResponseDTOs;
using WageTrackerApplication.DTOs.UniversalDTOs;

namespace WageTrackerApplication.ApiClient;

public class ApiClient : IApiClient
{
    //Client and base URL
    
    private readonly  RestClient _restClient;
    private readonly IApiAccess _apiAccess;
    private const string BaseUrl = "https://10.0.2.2:7222/api";
    
    //Max refresh attempts
    private const int MaxRefreshAttempts = 1; 
    
    //Base endpoints
    
    private const string AnnualTaxRatesEndpoint = "annualTaxRates";
    private const string AppSettingsEndpoint = "appSettings";
    private const string BusinessTripsEndpoint = "businessTrips";
    private const string EmploymentContractsEndpoint = "employmentContracts";
    private const string IdentityEndpoint = "identity";
    private const string PaychecksEndpoint = "paychecks";
    private const string TimeEntriesEndpoint = "timeEntries";
    private const string UserEndpoint = "users";
    private const string WorkplacesEndpoint = "workplaces";
    

    public ApiClient(IApiAccess apiAccess)
    {
        _restClient = new RestClient(BaseUrl);
        _apiAccess = apiAccess;
        
    }
    
    //AnnualTaxRates async methods
    
    public async Task<List<UserAnnualTaxRateDto>> GetUserAnnualTaxRatesAsync()
    {
        var endpoint = GetUserAnnualTaxRatesEndpoint();
        return await ExecuteAuthorizedRequestAsync<List<UserAnnualTaxRateDto>>(endpoint);
    }

    public async Task<UserAnnualTaxRateDto> GetUserAnnualTaxRateAsync(int year)
    {
        var endpoint = GetUserAnnualTaxRateEndpoint(year);
        return await ExecuteAuthorizedRequestAsync<UserAnnualTaxRateDto>(endpoint);
    }

    //AppSettings async methods
    
    public async Task<UserAppSettingsDto> GetUserAppSettingsAsync()
    {
        var endpoint = GetUserAppSettingsEndpoint();
        return await ExecuteAuthorizedRequestAsync<UserAppSettingsDto>(endpoint);
    }

    public async Task<T> UpdateUserAppSettingsAsync<T>(UserAppSettingsDto userAppSettingsDto) where T : notnull
    {
        var endpoint = GetUpdateUserAppSettingsEndpoint();
        return await PatchAsync<T>(endpoint, userAppSettingsDto);
    }

    public async Task<T> CreateUserAppSettingsAsync<T>(UserAppSettingsDto userAppSettingsDto) where T : notnull
    {
        var endpoint = GetCreateUserAppSettingsEndpoint();
        return await PostAsync<T>(endpoint, userAppSettingsDto);
    }

    //BusinessTrips async methods
    
    public async Task<List<BusinessTripDto>> GetEmploymentContractBusinessTripsAsync(int workplaceId, int contractId)
    {
        var endpoint = GetBusinessTripsEndpoint(workplaceId, contractId);
        return await ExecuteAuthorizedRequestAsync<List<BusinessTripDto>>(endpoint);
    }
    
    public async Task<BusinessTripDto> GetEmploymentContractBusinessTripAsync(int workplaceId, int contractId, int businessTripId)
    {
        var endpoint = GetBusinessTripEndpoint(workplaceId, contractId, businessTripId);
        return await ExecuteAuthorizedRequestAsync<BusinessTripDto>(endpoint);
    }

    //EmploymentContracts async methods
    
    public async Task<List<EmploymentContractDto>> GetWorkplaceEmploymentContracts(int workplaceId)
    {
        var endpoint = GetEmploymentContractsEndpoint(workplaceId);
        return await ExecuteAuthorizedRequestAsync<List<EmploymentContractDto>>(endpoint);
    }

    public async Task<EmploymentContractDto> GetWorkplaceEmploymentContractAsync(int workplaceId, int employmentContractId)
    {
        var endpoint = GetEmploymentContractEndpoint(workplaceId, employmentContractId);
        return await ExecuteAuthorizedRequestAsync<EmploymentContractDto>(endpoint);
    }

    //Identity async methods
    
    public async Task<T> RegisterUserAsync<T>(UserCredentialsDto userCredentialsRegister) where T : notnull
    {
        var endpoint = GetRegisterUserEndpoint();
        return await ExecutePublicRequestAsync<T>(endpoint, Method.Post, userCredentialsRegister);
    }

    public async Task<AuthTokenDto> LoginUserAsync(bool useCookies, bool useSessionCookies, UserCredentialsLoginDto userCredentialsLogin)
    {
        var endpoint = GetLoginUserEndpoint(useCookies, useSessionCookies);
        return await ExecutePublicRequestAsync<AuthTokenDto>(
            endpoint, 
            Method.Post, 
            userCredentialsLogin
        );
    }

    public async Task<AuthTokenDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequest)
    {
        var endpoint = GetRefreshTokenEndpoint();
        return await ExecutePublicRequestAsync<AuthTokenDto>(endpoint, Method.Post, refreshTokenRequest);
    }

    //Paycheck async methods
    
    public async Task<List<PaycheckDto>> GetEmploymentContractPaychecksAsync(int workplaceId, int contractId)
    {
        var endpoint = GetEmploymentContractPaychecksEndpoint(workplaceId, contractId);
        return await ExecuteAuthorizedRequestAsync<List<PaycheckDto>>(endpoint);
    }

    public async Task<PaycheckDto> GetEmploymentContractPaycheckAsync(int workplaceId, int contractId, int paycheckId)
    {
        var endpoint = GetEmploymentContractPaycheckEndpoint(workplaceId, contractId, paycheckId);
        return await ExecuteAuthorizedRequestAsync<PaycheckDto>(endpoint);
    }

    //TimeEntries async methods
    
    public async Task<List<TimeEntryDto>> GetEmploymentContractTimeEntriesAsync(int workplaceId, int contractId)
    {
        var endpoint = GetEmploymentContractTimeEntriesEndpoint(workplaceId, contractId);
        return await ExecuteAuthorizedRequestAsync<List<TimeEntryDto>>(endpoint);
    }

    public async Task<TimeEntryDto> GetEmploymentContractTimeEntryAsync(int workplaceId, int contractId, int timeEntryId)
    {
        var endpoint = GetEmploymentContractTimeEntryEndpoint(workplaceId, contractId, timeEntryId);
        return await ExecuteAuthorizedRequestAsync<TimeEntryDto>(endpoint);
    }

    //User async methods
    
    public async Task<T> UpdateUserDetailsAsync<T>(UpdateUserDetailsDto updateUserDetailsDto) where T : notnull
    {
        var endpoint = GetUpdateUserDetailsEndpoint();
        return await PatchAsync<T>(endpoint, updateUserDetailsDto);
    }

    //Workplaces async methods
    
    public Task<List<WorkplaceDto>> GetUserWorkplacesAsync()
    {
        var endpoint = GetUserWorkplacesEndpoint();
        return ExecuteAuthorizedRequestAsync<List<WorkplaceDto>>(endpoint);
    }

    public Task<WorkplaceDto> GetUserWorkplaceAsync(int workplaceId)
    {
        var endpoint = GetUserWorkplaceEndpoint(workplaceId);
        return ExecuteAuthorizedRequestAsync<WorkplaceDto>(endpoint);
    }
    
    //Helper methods for making request URLs
    
    //AnnualTaxRates URLs
    
    private string GetUserAnnualTaxRatesEndpoint() =>
        $"{AnnualTaxRatesEndpoint}";
    
    private string GetUserAnnualTaxRateEndpoint(int year) =>
        $"{AnnualTaxRatesEndpoint}/{year}";
    
    //Appsettings URLs
    
    private string GetUserAppSettingsEndpoint() =>
        $"{AppSettingsEndpoint}";
    
    private string GetUpdateUserAppSettingsEndpoint() =>
        $"{AppSettingsEndpoint}/update";
    
    private string GetCreateUserAppSettingsEndpoint() =>
        $"{AppSettingsEndpoint}/create";
    
    //BusinessTrips URLs
    
    private string GetBusinessTripsEndpoint(int workplaceId, int contractId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/" +
        $"{EmploymentContractsEndpoint}/{contractId}/" +
        $"{BusinessTripsEndpoint}";

    private string GetBusinessTripEndpoint(int workplaceId, int contractId, int businessTripId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/" +
        $"{EmploymentContractsEndpoint}/{contractId}/" +
        $"{BusinessTripsEndpoint}/{businessTripId}";
    
    //EmploymentContracts URLs
    
    private string GetEmploymentContractsEndpoint(int workplaceId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}";

    private string GetEmploymentContractEndpoint(int workplaceId, int contractId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}/{contractId}";
    
    //Identity URLs
    
    private string GetRegisterUserEndpoint() => $"{IdentityEndpoint}/register";
    
    private string GetLoginUserEndpoint(bool useCookies, bool useSessionCookies) =>
        $"{IdentityEndpoint}/login?useCookies={useCookies}&useSessionCookies=" +
        $"{useSessionCookies}";
    
    private string GetRefreshTokenEndpoint() =>
        $"{IdentityEndpoint}/refresh";
    
    //Paycheck URLs
    
    private string GetEmploymentContractPaychecksEndpoint(int workplaceId, int contractId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}/{contractId}/{PaychecksEndpoint}";

    private string GetEmploymentContractPaycheckEndpoint(int workplaceId, int contractId, int paycheckId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}/{contractId}/{PaychecksEndpoint}/{paycheckId}";
    
    //TimeEntries URLs
    
    private string GetEmploymentContractTimeEntriesEndpoint(int workplaceId, int contractId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}/{contractId}/{TimeEntriesEndpoint}";

    private string GetEmploymentContractTimeEntryEndpoint(int workplaceId, int contractId, int timeEntryId) =>
        $"{WorkplacesEndpoint}/{workplaceId}/{EmploymentContractsEndpoint}/{contractId}/{TimeEntriesEndpoint}/{timeEntryId}";
    
    //User URLs
    
    private string GetUpdateUserDetailsEndpoint() => $"{UserEndpoint}/update";

     //Workplaces URLs
     
     private string GetUserWorkplacesEndpoint() => $"{WorkplacesEndpoint}";
     
     private string GetUserWorkplaceEndpoint(int workplaceId) => $"{WorkplacesEndpoint}/{workplaceId}";
     
     //Logout helper

     public Task Logout()
     {
         return _apiAccess.ClearTokensAsync();
     }
    
    //Helper method for authorization 
    
    private async Task<RestRequest> CreateAuthorizedRequestAsync(string endpoint, Method method = Method.Get)
    {
        var request = new RestRequest(endpoint, method);
        var accessToken = await _apiAccess.GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(accessToken) || !await _apiAccess.IsAccessTokenValidAsync())
            throw new UnauthorizedAccessException();
        
        request.AddHeader("Authorization", $"Bearer {accessToken}");
        return request;
    }

    //Helper method for executing authorized requests
    
    private async Task<T> ExecuteAuthorizedRequestAsync<T>(string endpoint, 
        Method method = Method.Get, 
        object? body = null,
        int refreshAttempts=0) where T : notnull
    {
        var request = await CreateAuthorizedRequestAsync(endpoint, method);
        
        if (body != null)
            request.AddJsonBody(body);
        
        var response = await _restClient.ExecuteAsync<T>(request);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            if (refreshAttempts >= MaxRefreshAttempts)
                throw new UnauthorizedApiException(); // Refresh count exceeded

            var refreshToken = await _apiAccess.GetRefreshTokenAsync();
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new UnauthorizedApiException(); // Refresh not possible

            try
            {
                var newToken = await RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = refreshToken });
                await _apiAccess.SaveTokenAsync(newToken);

                // Request retry with new token, incrementing the refresh attempt counter
                return await ExecuteAuthorizedRequestAsync<T>(endpoint, method, body, refreshAttempts + 1);
            }
            catch
            {
                throw new UnauthorizedApiException(); // Refresh failed
            }
        }
        
        if(!response.IsSuccessful || response.Data is null)
            throw new ApiRequestException(
                $"API call failed: {response.ErrorMessage ?? response.StatusDescription}",
                response.StatusCode);
        
        return response.Data!;
    }
    
    //Helper method for executing requests that don't require authorization
    
    private async Task<T> ExecutePublicRequestAsync<T>(string endpoint, Method method = Method.Get, object? body = null) where T : notnull
    {
        var request = new RestRequest(endpoint, method);

        if(body != null)
            request.AddJsonBody(body);

        var response = await _restClient.ExecuteAsync<T>(request);

        if(!response.IsSuccessful || response.Data is null)
            throw new ApiRequestException(
                $"API call failed: {response.ErrorMessage ?? response.StatusDescription}",
                response.StatusCode);

        return response.Data!;
    }



    
    //Helper method for PATCH requests (updating data)
    private async Task<T> PatchAsync<T>(string endpoint, object body) where T : notnull
    {
        return await ExecuteAuthorizedRequestAsync<T>(endpoint, Method.Patch, body);
    }
    
    //Helper method for POST requests
    private async Task<T> PostAsync<T>(string endpoint, object body) where T : notnull
    {
        return await ExecuteAuthorizedRequestAsync<T>(endpoint, Method.Post, body);
    }


    
}