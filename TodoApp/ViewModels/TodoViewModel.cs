using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TodoApp.Models;
using TodoApp.Repositories;

namespace TodoApp.ViewModels;

public partial class TodoViewModel : ObservableObject
{
    private readonly ITodoRepository _repository;
    public TodoViewModel(ITodoRepository repository) => _repository = repository;

    public ObservableCollection<TodoItem> TodoItems { get; } = new();

    // [ObservableProperty] により NewTodoTitle プロパティが自動生成される
    // [NotifyCanExecuteChangedFor] により NewTodoTitle 変化時に AddTodoCommand を再評価する
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTodoCommand))]
    private string _newTodoTitle = string.Empty;

    public async Task InitializeAsync()
    {
        var items = await _repository.GetAllAsync();
        TodoItems.Clear();
        foreach (var item in items) TodoItems.Add(item);
    }

    [RelayCommand(CanExecute = nameof(CanAddTodo))]
    private async Task AddTodoAsync()
    {
        var item = new TodoItem { Title = NewTodoTitle.Trim() };
        await _repository.AddAsync(item);
        await _repository.SaveChangesAsync();
        TodoItems.Add(item);
        NewTodoTitle = string.Empty;
    }

    private bool CanAddTodo() => !string.IsNullOrWhiteSpace(NewTodoTitle);

    [RelayCommand]
    private async Task UpdateTodoAsync(TodoItem item)
    {
        await _repository.UpdateAsync(item);
        await _repository.SaveChangesAsync();
    }

    [RelayCommand]
    private async Task DeleteTodoAsync(TodoItem item)
    {
        await _repository.DeleteAsync(item);
        await _repository.SaveChangesAsync();
        TodoItems.Remove(item);
    }
}
