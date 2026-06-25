using Windows.Storage;

namespace TodoApp.Services;

public class AppSettings
{
    private readonly ApplicationDataContainer _s = ApplicationData.Current.LocalSettings;

    public bool ShowCompleted
    {
        get => _s.Values[nameof(ShowCompleted)] is not false;
        set => _s.Values[nameof(ShowCompleted)] = value;
    }
}
