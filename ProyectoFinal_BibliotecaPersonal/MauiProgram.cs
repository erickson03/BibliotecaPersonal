
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.ViewModels;
using ProyectoFinal_BibliotecaPersonal.Views;

namespace ProyectoFinal_BibliotecaPersonal;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<GoogleBooksService>();

        builder.Services.AddTransient<LibraryViewModel>();
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<BookDetailViewModel>();
        builder.Services.AddTransient<StatisticsViewModel>();
        builder.Services.AddTransient<AddBookViewModel>();

        builder.Services.AddSingleton<AppShell>();

        builder.Services.AddTransient<LibraryPage>();
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<BookDetailPage>();
        builder.Services.AddTransient<AddBookPage>();
        builder.Services.AddTransient<StatisticsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
