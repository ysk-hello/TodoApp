using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TodoApp.Models;

namespace TodoApp.ViewModels;

public class TodoViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // [CallerMemberName] によりプロパティ名を自動取得する
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // UIに自動通知するTODO一覧
    public ObservableCollection<TodoItem> TodoItems { get; } = new();

    private string _newTodoTitle = string.Empty;
    public string NewTodoTitle
    {
        get => _newTodoTitle;
        set
        {
            if (_newTodoTitle == value) return;
            _newTodoTitle = value;
            OnPropertyChanged();  // UIに通知
        }
    }

    private int _nextId = 1;
    public ICommand AddTodoCommand { get; }
    public ICommand DeleteTodoCommand { get; }

    public TodoViewModel()
    {
        // NewTodoTitle が空のときは追加コマンドを無効にする
        AddTodoCommand = new RelayCommand(AddTodo,
            () => !string.IsNullOrWhiteSpace(NewTodoTitle));
        DeleteTodoCommand = new RelayCommand<TodoItem>(DeleteTodo);
    }

    private void AddTodo()
    {
        TodoItems.Add(new TodoItem { Id = _nextId++, Title = NewTodoTitle.Trim() });
        NewTodoTitle = string.Empty;
    }

    private void DeleteTodo(TodoItem? item)
    {
        if (item != null) TodoItems.Remove(item);
    }
}
