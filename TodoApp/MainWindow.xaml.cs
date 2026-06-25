using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TodoApp.Views;
using Windows.ApplicationModel.Resources;
using Windows.Graphics;

namespace TodoApp;

public sealed partial class MainWindow : Window
{
    private AppWindow _appWindow = null!;

    public MainWindow()
    {
        this.InitializeComponent();
        _appWindow = GetAppWindow();
        Title = ResourceLoader.GetForViewIndependentUse().GetString("AppTitle");
        RestoreWindowPositionAndSize();
        _appWindow.Closing += AppWindow_Closing;

        ContentFrame.Navigated += ContentFrame_Navigated;
        ContentFrame.Navigate(typeof(TodoListPage));
        NavView.SelectedItem = NavView.MenuItems[0];
    }

    private AppWindow GetAppWindow()
    {
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
        return AppWindow.GetFromWindowId(windowId);
    }

    private void SaveWindowPositionAndSize()
    {
        var s = Windows.Storage.ApplicationData.Current.LocalSettings.Values;
        s["WindowX"] = _appWindow.Position.X;
        s["WindowY"] = _appWindow.Position.Y;
        s["WindowWidth"] = _appWindow.Size.Width;
        s["WindowHeight"] = _appWindow.Size.Height;
    }

    private void RestoreWindowPositionAndSize()
    {
        var s = Windows.Storage.ApplicationData.Current.LocalSettings.Values;
        if (s.ContainsKey("WindowX"))
        {
            _appWindow.MoveAndResize(new RectInt32(
                (int)s["WindowX"]!, (int)s["WindowY"]!,
                (int)s["WindowWidth"]!, (int)s["WindowHeight"]!));
        }
        else
        {
            _appWindow.Resize(new SizeInt32(960, 720));
        }
    }

    private void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        SaveWindowPositionAndSize();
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
