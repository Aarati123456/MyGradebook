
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
        builder.Services.AddSingleton<SubjectService>();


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
            db.Database.ExecuteSqlRaw("""
    CREATE TABLE IF NOT EXISTS Subjects (
        Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
        SubjectCode TEXT NOT NULL,
        SubjectName TEXT NOT NULL,
        CreditHours INTEGER NOT NULL,
        Semester TEXT NOT NULL,
        Description TEXT NOT NULL
    );
    """);

db.Database.ExecuteSqlRaw("""
    CREATE UNIQUE INDEX IF NOT EXISTS IX_Subjects_SubjectCode
    ON Subjects (SubjectCode);
    """);
        }

        return app;
    }
}
