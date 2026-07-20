using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TodoApp.Models;

namespace TodoApp.ViewModels;

public partial class TodoViewModel : ObservableObject
{
    // The to-do list, which notifies the UI automatically
    public ObservableCollection<TodoItem> TodoItems { get; } = new();

    // [ObservableProperty] generates the NewTodoTitle property
    // [NotifyCanExecuteChangedFor] re-evaluates AddTodoCommand when NewTodoTitle changes
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTodoCommand))]
    private string _newTodoTitle = string.Empty;

    private int _nextId = 1;

    [RelayCommand(CanExecute = nameof(CanAddTodo))]
    private void AddTodo()
    {
        TodoItems.Add(new TodoItem { Id = _nextId++, Title = NewTodoTitle.Trim() });
        NewTodoTitle = string.Empty;
    }

    private bool CanAddTodo() => !string.IsNullOrWhiteSpace(NewTodoTitle);

    [RelayCommand]
    private void DeleteTodo(TodoItem item) => TodoItems.Remove(item);
}
