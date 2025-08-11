using Microsoft.Extensions.Logging;
using StepCounterApp.Services;

#if IOS
using StepCounterApp.Platforms.iOS;
#endif

namespace StepCounterApp;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif
        
#if IOS
        builder.Services.AddSingleton<IStepCounterService, StepCounterService>();
#endif

        builder.Services.AddTransient<MainPage>();
        return builder.Build();
    }
}