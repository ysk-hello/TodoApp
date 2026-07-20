using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Data;
using TodoApp.Repositories;
using TodoApp.Services;
using TodoApp.ViewModels;

namespace TodoApp;

public static class ServiceExtensions
{
    public static IServiceCollection AddTodoAppServices(this IServiceCollection services)
    {
        services.AddDbContext<TodoDbContext>(options =>
            options.UseSqlite(GetConnectionString()),
            ServiceLifetime.Transient);

        services.AddTransient<ITodoRepository, TodoRepository>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<AppSettings>();
        services.AddSingleton<TodoViewModel>();
        services.AddTransient<SettingsViewModel>();
        return services;
    }

    private static string GetConnectionString()
    {
        var appDir = Windows.Storage.ApplicationData.Current.LocalFolder.Path;
        Directory.CreateDirectory(appDir);  // Create the folder (no exception if it exists)
        var dbPath = Path.Combine(appDir, "todo.db");
        return $"Data Source={dbPath}";
    }
}
