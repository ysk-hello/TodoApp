using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using NLog;
using System.Collections.ObjectModel;
using System.ComponentModel;
using TodoApp.Models;
using TodoApp.Repositories;
using TodoApp.Services;

namespace TodoApp.ViewModels;

public partial class TodoViewModel : ObservableObject
{
    private static readonly Logger _logger = LogManager.GetCurrentClassLogger();
    private readonly ITodoRepository _repository;
    private readonly IDialogService _dialogService;
    private readonly DispatcherQueue _dispatcherQueue;

    public TodoViewModel(ITodoRepository repository, IDialogService dialogService)
    {
        _repository = repository;
        _dialogService = dialogService;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
    }

    public ObservableCollection<TodoItem> TodoItems { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTodoCommand))]
    private string _newTodoTitle = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty] private bool _isInfoBarOpen;
    [ObservableProperty] private InfoBarSeverity _infoBarSeverity = InfoBarSeverity.Informational;
    [ObservableProperty] private string _infoBarTitle = string.Empty;
    [ObservableProperty] private string _infoBarMessage = string.Empty;

    private void ShowInfoBar(string title, string message,
        InfoBarSeverity severity = InfoBarSeverity.Success)
    {
        InfoBarTitle = title;
        InfoBarMessage = message;
        InfoBarSeverity = severity;
        IsInfoBarOpen = true;
    }

    public async Task InitializeAsync()
    {
        IsLoading = true;
        try
        {
            await Task.Delay(1000);

            var items = await _repository.GetAllAsync();
            TodoItems.Clear();
            foreach (var item in items)
            {
                // 各 TodoItem の変更を監視（チェックボックス操作を検知するため）
                item.PropertyChanged += OnTodoItemPropertyChanged;
                TodoItems.Add(item);
            }
            _logger.Info("TODOリスト読み込み完了: {Count}件", items.Count);
        }
        catch (Exception ex) { _logger.Error(ex, "読み込みに失敗しました"); }
        finally { IsLoading = false; }
    }

    [RelayCommand(CanExecute = nameof(CanAddTodo))]
    private async Task AddTodoAsync()
    {
        var title = NewTodoTitle.Trim();
        try
        {
            var item = new TodoItem { Title = title };
            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            item.PropertyChanged += OnTodoItemPropertyChanged;
            TodoItems.Add(item);
            NewTodoTitle = string.Empty;
            _logger.Info("TODO追加完了: Id={TodoId}, Title={TodoTitle}", item.Id, item.Title);
            ShowInfoBar("追加しました", $"「{item.Title}」を追加しました");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "TODO追加に失敗: {TodoTitle}", title);
            ShowInfoBar("エラー", "追加中にエラーが発生しました。", InfoBarSeverity.Error);
        }
    }

    private bool CanAddTodo() => !string.IsNullOrWhiteSpace(NewTodoTitle);

    private async void OnTodoItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TodoItem.IsCompleted) && sender is TodoItem item)
        {
            try
            {
                await _repository.UpdateAsync(item);
                await _repository.SaveChangesAsync();
                _logger.Info("TODO完了状態を更新: Id={TodoId}, IsCompleted={IsCompleted}", item.Id, item.IsCompleted);
            }
            catch (Exception ex) { _logger.Error(ex, "TODO更新に失敗: Id={TodoId}", item.Id); }
        }
    }

    [RelayCommand]
    private async Task DeleteTodoAsync(TodoItem item)
    {
        if (!await _dialogService.ShowConfirmAsync("削除の確認", $"「{item.Title}」を削除しますか？"))
            return;

        try
        {
            item.PropertyChanged -= OnTodoItemPropertyChanged;
            await _repository.DeleteAsync(item);
            await _repository.SaveChangesAsync();
            TodoItems.Remove(item);
            _logger.Info("TODO削除完了: Id={TodoId}", item.Id);
            ShowInfoBar("削除しました", $"「{item.Title}」を削除しました");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "TODO削除に失敗: Id={TodoId}", item.Id);
            ShowInfoBar("エラー", "削除中にエラーが発生しました。", InfoBarSeverity.Error);
        }
    }
}
