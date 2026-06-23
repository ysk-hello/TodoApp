using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TodoApp.Models;

public partial class TodoItem : ObservableObject
{
    public int Id { get; set; }
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private bool _isCompleted;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
