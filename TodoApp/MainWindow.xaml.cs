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
    }

    // DataTemplate 内は TodoItem スコープのため ViewModel に直接アクセスできない
    // コードビハインドで DeleteTodoCommand への橋渡しを行う
    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: TodoItem item })
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
