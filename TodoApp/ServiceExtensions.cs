using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.ViewModels;
// using TodoApp.Data;  // TodoDbContext を作成後に有効化

namespace TodoApp;

public static class ServiceExtensions
{
    public static IServiceCollection AddTodoAppServices(this IServiceCollection services)
    {
        // TodoDbContext を作成後に、有効化する
        // services.AddDbContext<TodoDbContext>(options =>
        //     options.UseSqlite(GetConnectionString()),
        //     ServiceLifetime.Transient);

        services.AddSingleton<TodoViewModel>();
        return services;
    }

    private static string GetConnectionString()
    {
        var appDir = Windows.Storage.ApplicationData.Current.LocalFolder.Path;
        Directory.CreateDirectory(appDir);  // フォルダ作成（既存でも例外なし）
        var dbPath = Path.Combine(appDir, "todo.db");
        return $"Data Source={dbPath}";
    }
}
