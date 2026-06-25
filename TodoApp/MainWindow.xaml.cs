using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TodoApp.Views;

namespace TodoApp;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        ContentFrame.Navigated += ContentFrame_Navigated;
        ContentFrame.Navigate(typeof(TodoListPage));
        NavView.SelectedItem = NavView.MenuItems[0];
    }

    private void NavView_SelectionChanged(NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
        {
            var pageType = item.Tag?.ToString() switch
            {
                "TodoList" => typeof(TodoListPage),
                "Settings" => typeof(SettingsPage),
                _ => null
            };
            if (pageType != null && ContentFrame.CurrentSourcePageType != pageType)
                ContentFrame.Navigate(pageType);
        }
    }

    private void NavView_BackRequested(NavigationView sender,
        NavigationViewBackRequestedEventArgs args)
    {
        if (ContentFrame.CanGoBack) ContentFrame.GoBack();
    }

    private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
    {
        NavView.IsBackEnabled = ContentFrame.CanGoBack;
        if (e.SourcePageType == typeof(TodoListPage))
            NavView.SelectedItem = NavView.MenuItems[0];
        else if (e.SourcePageType == typeof(SettingsPage))
            NavView.SelectedItem = NavView.FooterMenuItems[0];
    }
}
