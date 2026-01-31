using System.Windows.Input;
using WageTrackerApplication.ApiClient;
using WageTrackerApplication.DTOs.RequestDTOs;

namespace WageTrackerApplication.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IApiClient _apiClient;
    
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => SetField(ref _email, value);
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => SetField(ref _password, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetField(ref _errorMessage, value);
    }

    public ICommand LoginUserCommand { get; }

    public LoginViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
        LoginUserCommand = new Command(async _ => await LoginUserAsync());
    }
    
    private async Task LoginUserAsync()
    {
        try
        {
            ErrorMessage = "";

            var dto = new UserCredentialsLoginDto
            {
                Email = Email,
                Password = Password
            };

            var token = await _apiClient.LoginUserAsync(false, false, dto);
            
            System.Diagnostics.Debug.WriteLine("Token: " + token);

            await Shell.Current.GoToAsync("//MainPage");
        }
        catch(Exception ex)
        {
            ErrorMessage = "Nieprawidłowy login lub hasło" + ex;
        }
    }

    
}