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
        // Loaded 後は XamlRoot が確実に取得できる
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

        // 初回のみ TeachingTip を表示
        var settings = Windows.Storage.ApplicationData.Current.LocalSettings;
        if (!settings.Values.ContainsKey("TeachingTipShown"))
        {
            AddButtonTip.IsOpen = true;
            settings.Values["TeachingTipShown"] = true;
        }
    }

    // DataTemplate 内は TodoItem スコープのため ViewModel に直接アクセスできない
    // コードビハインドで DeleteTodoCommand への橋渡しを行う
    private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (sender is Button { Tag: TodoItem item })
            ViewModel.DeleteTodoCommand.Execute(item);
    }
}
