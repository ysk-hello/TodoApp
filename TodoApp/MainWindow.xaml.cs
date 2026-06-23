using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using TodoApp.Models;
using TodoApp.ViewModels;

namespace TodoApp;

public sealed partial class MainWindow : Window
{
    public TodoViewModel ViewModel { get; } = new TodoViewModel();

    public MainWindow()
    {
        this.InitializeComponent();
        TodoListView.ItemsSource = ViewModel.TodoItems;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NewTodoTitle = NewTodoTextBox.Text;
        if (ViewModel.AddTodoCommand.CanExecute(null))
            ViewModel.AddTodoCommand.Execute(null);
    }

    private void NewTodoTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            AddButton_Click(sender, e);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is TodoItem item)
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
