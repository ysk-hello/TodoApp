using Microsoft.Extensions.DependencyInjection;
using TodoApp.ViewModels;

namespace TodoApp;

public static class ServiceExtensions
{
    public static IServiceCollection AddTodoAppServices(this IServiceCollection services)
    {
        services.AddSingleton<TodoViewModel>();
        // 後の章でRepository・DbContextを追加
        return services;
    }
}
