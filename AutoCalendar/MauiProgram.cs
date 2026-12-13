using Microsoft.Extensions.Logging;
using AutoCalendar.Services;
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
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Database
        builder.Services.AddSingleton<IDatabaseService, DatabaseService>();

        // Services
        builder.Services.AddSingleton<CalendarService>();
        builder.Services.AddSingleton<PasswordService>();
        builder.Services.AddSingleton<UserService>();

        // ViewModels
        builder.Services.AddTransient<CalendarViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}