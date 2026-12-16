using Microsoft.Extensions.Logging;
using AutoCalendar.Configuration;
using AutoCalendar.Services;
using AutoCalendar.Services.AI;
using AutoCalendar.ViewModels;

namespace AutoCalendar;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont(
                    "OpenSans-Regular.ttf",
                    "OpenSansRegular"
                );

                fonts.AddFont(
                    "OpenSans-Semibold.ttf",
                    "OpenSansSemibold"
                );
            });

        // Database
        builder.Services.AddSingleton<
            IDatabaseService,
            DatabaseService
        >();

        // Services
        builder.Services.AddSingleton<CalendarService>();
        builder.Services.AddSingleton<UserService>();
        builder.Services.AddSingleton<PasswordService>();

        // HTTP Client
        builder.Services.AddSingleton<HttpClient>(_ =>
        {
            return new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(
                    AIConstants.TimeoutSeconds
                )
            };
        });

        // AI Services
        builder.Services.AddSingleton<
            IAIService,
            GeminiService
        >();

        builder.Services.AddSingleton<CalendarAIService>();

        // ViewModels
        builder.Services.AddTransient<CalendarViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}