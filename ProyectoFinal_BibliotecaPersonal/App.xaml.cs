
using Microsoft.Extensions.DependencyInjection;

namespace ProyectoFinal_BibliotecaPersonal;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        AppShell appShell = _services.GetRequiredService<AppShell>();
        return new Window(appShell);
    }
}
