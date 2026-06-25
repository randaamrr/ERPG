using Microsoft.Extensions.Logging;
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

        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddTransient<Views.LoginPage>();
        builder.Services.AddTransient<Views.ProductsPage>();
        builder.Services.AddTransient<Views.AddProductPage>();

        return builder.Build();
    }
}