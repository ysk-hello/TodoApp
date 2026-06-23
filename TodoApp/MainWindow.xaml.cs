using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.Collections.ObjectModel;

namespace TodoApp;

public sealed partial class MainWindow : Window
{
    // ObservableCollectionは追加・削除をUIに自動通知する
    private readonly ObservableCollection<string> _todoItems = new();

    public MainWindow()
    {
        this.InitializeComponent();
        TodoListView.ItemsSource = _todoItems;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var title = NewTodoTextBox.Text.Trim();
        if (string.IsNullOrEmpty(title)) return;

        _todoItems.Add(title);
        NewTodoTextBox.Text = string.Empty;
        NewTodoTextBox.Focus(FocusState.Programmatic);
    }

    private void NewTodoTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            AddButton_Click(sender, e);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string title)
            _todoItems.Remove(title);
    }
}
