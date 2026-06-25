using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ERP.AdminApp.Data;
using ERP.AdminApp.Services;

namespace ERP.AdminApp;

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

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "erp.db");
        builder.Services.AddDbContext<LocalDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddTransient<AuthService>();
        builder.Services.AddTransient<Views.LoginPage>();
        builder.Services.AddTransient<Views.ProductsPage>();
        builder.Services.AddTransient<Views.AddProductPage>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            context.SeedAsync().GetAwaiter().GetResult();
        }

        return app;
    }
}
