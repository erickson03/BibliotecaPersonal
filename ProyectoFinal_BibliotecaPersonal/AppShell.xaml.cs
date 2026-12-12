
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;
using ProyectoFinal_BibliotecaPersonal.Views;

namespace ProyectoFinal_BibliotecaPersonal;

public partial class AppShell : Shell
{
    private readonly MenuItem _themeMenuItem;

    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        Routing.RegisterRoute("addbook", typeof(AddBookPage));
        Routing.RegisterRoute("bookdetail", typeof(BookDetailPage));

        FlyoutItem libraryItem = new()
        {
            Title = "Mi biblioteca",
            Route = "library",
            Items =
            {
                new ShellContent
                {
                    Title = "Mi biblioteca",
                    Route = "library-content",
                    Content = services.GetRequiredService<LibraryPage>()
                }
            }
        };

        FlyoutItem searchItem = new()
        {
            Title = "Explorar libros",
            Route = "explore",
            Items =
            {
                new ShellContent
                {
                    Title = "Explorar libros",
                    Route = "explore-content",
                    Content = services.GetRequiredService<SearchPage>()
                }
            }
        };

        FlyoutItem statisticsItem = new()
        {
            Title = "Estadísticas",
            Route = "statistics",
            Items =
            {
                new ShellContent
                {
                    Title = "Estadísticas",
                    Route = "statistics-content",
                    Content = services.GetRequiredService<StatisticsPage>()
                }
            }
        };

        Items.Add(libraryItem);
        Items.Add(searchItem);
        Items.Add(statisticsItem);

        _themeMenuItem = new MenuItem
        {
            Text = GetThemeMenuText()
        };

        _themeMenuItem.Clicked += OnThemeMenuItemClicked;

        // Agregar la opción de apariencia al menú lateral.
        Items.Add(_themeMenuItem);
    }

    private async void OnThemeMenuItemClicked(object? sender, EventArgs e)
    {
        Application.Current!.UserAppTheme =
            Application.Current.UserAppTheme switch
            {
                AppTheme.Unspecified => AppTheme.Light,
                AppTheme.Light => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };

        _themeMenuItem.Text = GetThemeMenuText();

        string themeName = Application.Current.UserAppTheme switch
        {
            AppTheme.Light => "Claro",
            AppTheme.Dark => "Oscuro",
            _ => "Sistema"
        };

        await DisplayAlert(
            "Apariencia actualizada",
            $"El tema de la aplicación ahora es: {themeName}.",
            "Aceptar");
    }

    private static string GetThemeMenuText()
    {
        string themeName = Application.Current?.UserAppTheme switch
        {
            AppTheme.Light => "Claro",
            AppTheme.Dark => "Oscuro",
            _ => "Sistema"
        };

        return $"Cambiar tema: {themeName}";
    }
}
