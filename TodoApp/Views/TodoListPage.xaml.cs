using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TodoApp.Models;
using TodoApp.Services;
using TodoApp.ViewModels;

namespace TodoApp.Views;

public sealed partial class TodoListPage : Page
{
    public TodoViewModel ViewModel { get; }

    public TodoListPage()
    {
        this.InitializeComponent();
        ViewModel = App.Services.GetRequiredService<TodoViewModel>();
        // After Loaded, XamlRoot is guaranteed to be available
        this.Loaded += (_, _) =>
        {
            var dialogService = (DialogService)App.Services.GetRequiredService<IDialogService>();
            dialogService.SetXamlRoot(this.XamlRoot);
        };
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        await ViewModel.InitializeAsync();

        // Show the TeachingTip only on the first run
        var settings = Windows.Storage.ApplicationData.Current.LocalSettings;
        if (!settings.Values.ContainsKey("TeachingTipShown"))
        {
            AddButtonTip.IsOpen = true;
            settings.Values["TeachingTipShown"] = true;
        }
    }

    // Inside a DataTemplate the scope is TodoItem, so the ViewModel isn't directly accessible.
    // The code-behind bridges the call over to DeleteTodoCommand.
    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (sender is Button { Tag: TodoItem item })
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
