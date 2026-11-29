using TodoMauiApp.Services;
using TodoMauiApp.ViewModels;
using TodoMauiApp.Views;

namespace TodoMauiApp;

public static class MauiProgram
{
    public static IServiceProvider Services { get; private set; } = null!;

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        builder.Services.AddSingleton(new HttpClient());
        builder.Services.AddSingleton<TodoApiService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        var app = builder.Build();
        Services = app.Services;
        return app;
    }
}
