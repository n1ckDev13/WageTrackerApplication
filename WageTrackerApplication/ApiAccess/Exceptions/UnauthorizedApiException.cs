namespace WageTrackerApplication.ApiAccess.Exceptions;

public sealed class UnauthorizedApiException : Exception
{
    public UnauthorizedApiException() : base("Unauthorized access to the API.")
    {
        
        
    }
    
   
}