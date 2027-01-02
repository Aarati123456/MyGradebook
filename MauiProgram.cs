
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using MyGradebook.Data;
using MyGradebook.Services;

namespace MyGradebook;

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
            });

        builder.Services.AddMauiBlazorWebView();

        // SQLite Database Registration
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite(
                $"Data Source={Path.Combine(FileSystem.AppDataDirectory, "mygradebook.db")}"));

        // Student Service Registration
        builder.Services.AddSingleton<StudentService>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Build Application
        var app = builder.Build();

        // Create SQLite Database
        using (var scope = app.Services.CreateScope())
        {
            var dbFactory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<AppDbContext>>();

            using var db = dbFactory.CreateDbContext();
            db.Database.EnsureCreated();
        }

        return app;
    }
}
