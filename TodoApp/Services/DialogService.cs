using Microsoft.UI.Xaml.Controls;

namespace TodoApp.Services;

public class DialogService : IDialogService
{
    private Microsoft.UI.Xaml.XamlRoot? _xamlRoot;
    public void SetXamlRoot(Microsoft.UI.Xaml.XamlRoot root) => _xamlRoot = root;

    public async Task<bool> ShowConfirmAsync(string title, string message)
    {
        if (_xamlRoot == null) return false;
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = _xamlRoot
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    public async Task ShowErrorAsync(string title, string message)
    {
        if (_xamlRoot == null) return;
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            CloseButtonText = "OK",
            XamlRoot = _xamlRoot
        };
        await dialog.ShowAsync();
    }
}
