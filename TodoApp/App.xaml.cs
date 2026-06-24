using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;

namespace TodoApp;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    private Window? _window;

    public App()
    {
        this.InitializeComponent();
        var services = new ServiceCollection();
        services.AddTodoAppServices();
        Services = services.BuildServiceProvider();
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}
