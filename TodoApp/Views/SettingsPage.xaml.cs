using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using TodoApp.ViewModels;

namespace TodoApp.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; }

    public SettingsPage()
    {
        this.InitializeComponent();
        ViewModel = App.Services.GetRequiredService<SettingsViewModel>();
    }
}
