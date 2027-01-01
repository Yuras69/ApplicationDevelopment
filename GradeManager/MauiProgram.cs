using GradeManager.Core;
using GradeManager.Core.Data;
using Microsoft.Extensions.Logging;

namespace GradeManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddGradeManager(FileSystem.AppDataDirectory);

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        app.Services.GetRequiredService<Database>().Initialise();
        return app;
    }
}
