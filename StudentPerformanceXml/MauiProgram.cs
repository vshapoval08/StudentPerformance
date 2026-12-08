using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using StudentPerformanceXml.Services;
using StudentPerformanceXml.ViewModels;

namespace StudentPerformanceXml;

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

        builder.ConfigureLifecycleEvents(events =>
        {
#if WINDOWS
            events.AddWindows(windows => windows.OnWindowCreated(window =>
            {
                window.AppWindow.Closing += async (_, args) =>
                {
                    args.Cancel = true;
                    var viewModel = IPlatformApplication.Current?.Services.GetService<MainViewModel>();
                    if (viewModel is not null)
                        await viewModel.ExitAsync();
                };
            }));
#endif
        });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<IDialogService, DialogService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}