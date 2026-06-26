using Moq;
using TodoApp.Models;
using TodoApp.Repositories;
using TodoApp.Services;
using TodoApp.ViewModels;

namespace TodoApp.Tests;

[TestClass]
public class TodoViewModelTests
{
    private Mock<ITodoRepository> _repo = null!;
    private Mock<IDialogService> _dialogService = null!;
    private TodoViewModel _vm = null!;

    [TestInitialize]
    public void Setup()
    {
        _repo = new Mock<ITodoRepository>();
        _dialogService = new Mock<IDialogService>();
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TodoItem>());
        _vm = new TodoViewModel(_repo.Object, _dialogService.Object);
    }

    [TestMethod]
    public async Task InitializeAsync_LoadsItemsFromRepository()
    {
        var items = new List<TodoItem>
        {
            new() { Id = 1, Title = "タスク1" },
            new() { Id = 2, Title = "タスク2", IsCompleted = true }
        };
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(items);

        await _vm.InitializeAsync();

        Assert.HasCount(2, _vm.TodoItems);
        Assert.AreEqual("タスク1", _vm.TodoItems[0].Title);
    }

    [TestMethod]
    public async Task AddTodo_WhenTitleEmpty_CannotExecute()
    {
        await _vm.InitializeAsync();
        _vm.NewTodoTitle = string.Empty;

        // 空タイトルではコマンドが実行不可（UIではボタンが無効化される）
        Assert.IsFalse(_vm.AddTodoCommand.CanExecute(null));
    }

    [TestMethod]
    public async Task AddTodo_WhenTitleValid_AddsToRepository()
    {
        await _vm.InitializeAsync();
        _vm.NewTodoTitle = "新しいタスク";

        await _vm.AddTodoCommand.ExecuteAsync(null);

        _repo.Verify(r => r.AddAsync(It.Is<TodoItem>(t => t.Title == "新しいタスク")), Times.Once);
        Assert.HasCount(1, _vm.TodoItems);
        Assert.AreEqual(string.Empty, _vm.NewTodoTitle);
    }
}
