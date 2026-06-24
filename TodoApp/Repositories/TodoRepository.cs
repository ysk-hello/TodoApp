using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;
    public TodoRepository(TodoDbContext context) => _context = context;

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync()
        => await _context.TodoItems.OrderBy(t => t.CreatedAt).ToListAsync();

    public async Task<TodoItem?> GetByIdAsync(int id)
        => await _context.TodoItems.FindAsync(id);

    public async Task AddAsync(TodoItem item) => await _context.TodoItems.AddAsync(item);
    public Task UpdateAsync(TodoItem item) { _context.TodoItems.Update(item); return Task.CompletedTask; }
    public Task DeleteAsync(TodoItem item) { _context.TodoItems.Remove(item); return Task.CompletedTask; }
    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}
