using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TodoApp.Models;
using TodoApp.ViewModels;

namespace TodoApp.Views;

public sealed partial class TodoListPage : Page
{
    public TodoViewModel ViewModel { get; }

    public TodoListPage()
    {
        this.InitializeComponent();
        ViewModel = App.Services.GetRequiredService<TodoViewModel>();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.InitializeAsync();
    }

    // DataTemplate 内は TodoItem スコープのため ViewModel に直接アクセスできない
    // コードビハインドで DeleteTodoCommand への橋渡しを行う
    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (sender is Button { Tag: TodoItem item })
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
