using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TodoApp.Models;
using TodoApp.ViewModels;

namespace TodoApp;

public sealed partial class MainWindow : Window
{
    public TodoViewModel ViewModel { get; }

    public MainWindow()
    {
        this.InitializeComponent();
        ViewModel = App.Services.GetRequiredService<TodoViewModel>();

        this.Activated += OnFirstActivated;
    }

    // Initialize only on the first activation at startup.
    // Once it has run, unsubscribe itself so it isn't called on subsequent reactivations.
    private async void OnFirstActivated(object sender, WindowActivatedEventArgs e)
    {
        this.Activated -= OnFirstActivated;
        await ViewModel.InitializeAsync();
    }

    // Inside a DataTemplate the scope is TodoItem, so the ViewModel isn't directly accessible.
    // The code-behind bridges the call over to DeleteTodoCommand.
    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: TodoItem item })
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
