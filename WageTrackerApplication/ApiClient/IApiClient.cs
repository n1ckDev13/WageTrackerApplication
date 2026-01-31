using WageTrackerApplication.DTOs.RequestDTOs;
using WageTrackerApplication.DTOs.ResponseDTOs;
using WageTrackerApplication.DTOs.UniversalDTOs;

namespace WageTrackerApplication.ApiClient;


public interface IApiClient
{
    //AnnualTaxRates methods
    Task<List<UserAnnualTaxRateDto>> GetUserAnnualTaxRatesAsync();
    Task<UserAnnualTaxRateDto> GetUserAnnualTaxRateAsync(int year);
    
    //AppSettings methods
    Task<UserAppSettingsDto> GetUserAppSettingsAsync();
    Task<T> UpdateUserAppSettingsAsync<T>(UserAppSettingsDto userAppSettingsDto) where T : notnull;
    Task<T> CreateUserAppSettingsAsync<T>(UserAppSettingsDto userAppSettingsDto) where T : notnull;
    
    //BusinessTrips methods
    Task<List<BusinessTripDto>> GetEmploymentContractBusinessTripsAsync(int workplaceId, int contractId);
    Task<BusinessTripDto> GetEmploymentContractBusinessTripAsync(int workplaceId, int contractId, int businessTripId);
    
    //EmploymentContracts methods
    Task<List<EmploymentContractDto>> GetWorkplaceEmploymentContracts(int workplaceId);
    Task<EmploymentContractDto> GetWorkplaceEmploymentContractAsync(int workplaceId, int employmentContractId);
    
    //Identity methods
    Task<T> RegisterUserAsync<T>(UserCredentialsDto userCredentialsRegister) where T : notnull;
    Task<AuthTokenDto> LoginUserAsync(bool useCookies, bool useSessionCookies, UserCredentialsLoginDto userCredentialsLogin);
    Task<AuthTokenDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequest);
    
    //Paycheck methods
    Task<List<PaycheckDto>> GetEmploymentContractPaychecksAsync(int workplaceId, int contractId);
    Task<PaycheckDto> GetEmploymentContractPaycheckAsync(int workplaceId, int contractId, int paycheckId);
    
    //TimeEntries methods
    Task<List<TimeEntryDto>> GetEmploymentContractTimeEntriesAsync(int workplaceId, int contractId);
    Task<TimeEntryDto> GetEmploymentContractTimeEntryAsync(int workplaceId, int contractId, int timeEntryId);
    
    //User methods
    Task<T> UpdateUserDetailsAsync<T>(UpdateUserDetailsDto updateUserDetailsDto) where T : notnull;
    
    //Workplaces methods 
    Task<List<WorkplaceDto>> GetUserWorkplacesAsync();
    Task<WorkplaceDto> GetUserWorkplaceAsync(int workplaceId);
}