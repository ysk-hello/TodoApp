using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using NLog;
using TodoApp.Data;

namespace TodoApp;

public partial class App : Application
{
    private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

    public static IServiceProvider Services { get; private set; } = null!;
    private Window? _window;

    public App()
    {
        this.InitializeComponent();
        LogManager.Setup().LoadConfigurationFromFile("nlog.config");
        _logger.Info("To-Do app started. Version: {Version}",
            System.Reflection.Assembly.GetExecutingAssembly().GetName().Version);

        var services = new ServiceCollection();
        services.AddTodoAppServices();
        Services = services.BuildServiceProvider();
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
        db.Database.Migrate();

        _window = new MainWindow();
        _window.Activate();
    }
}
