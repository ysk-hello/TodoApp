using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Services;

namespace TodoApp.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly AppSettings _settings;

    public SettingsViewModel(AppSettings settings)
    {
        _settings = settings;
        _showCompleted = settings.ShowCompleted;
    }

    [ObservableProperty] private bool _showCompleted;

    [RelayCommand]
    private void Save()
    {
        _settings.ShowCompleted = ShowCompleted;
    }
}
