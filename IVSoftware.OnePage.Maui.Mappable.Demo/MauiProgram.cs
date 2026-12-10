using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Microsoft.Maui.LifecycleEvents;

namespace IVSoftware.OnePage.Maui.Mappable.Demo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

#if WINDOWS
        builder.ConfigureLifecycleEvents(events => events.AddWindows(windows =>
            windows.OnWindowCreated(WinUI.App.InitializeWindowPlacement)));
#endif

        return builder.Build();
    }
}
