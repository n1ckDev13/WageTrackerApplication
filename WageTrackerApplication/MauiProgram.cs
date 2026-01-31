using Microsoft.Extensions.Logging;
using WageTrackerApplication.ApiAccess;
using WageTrackerApplication.ApiClient;
using WageTrackerApplication.ViewModels;
using WageTrackerApplication.Views;

namespace WageTrackerApplication;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        
        builder.Services.AddSingleton<IApiAccess, ApiAccess.ApiAccess>();
        builder.Services.AddSingleton<IApiClient, ApiClient.ApiClient>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}