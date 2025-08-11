using Microsoft.Extensions.Logging;
using StepCounterApp.Services;
#if ANDROID
using StepCounterApp.Platforms.Android.Services;
#elif IOS
using StepCounterApp.Platforms.iOS.Services;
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

#if ANDROID
        builder.Services.AddSingleton<IStepCounterService, StepCounterApp.Platforms.Android.Services.StepCounterService>();
#elif IOS
        builder.Services.AddSingleton<IStepCounterService, StepCounterApp.Platforms.iOS.Services.StepCounterService>();
#endif
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}