using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Models;

[Table("TodoItems")]
public partial class TodoItem : ObservableValidator
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private Priority _priority = Priority.Medium;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum Priority { Low, Medium, High }
