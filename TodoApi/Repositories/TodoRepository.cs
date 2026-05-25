using TodoApi.Models;

namespace TodoApi.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _context;

    public TodoRepository(AppDbContext context) => _context = context;

    public IEnumerable<TodoItem> GetAll() => _context.Todos.ToList();
    
    public TodoItem? GetById(int id) => _context.Todos.Find(id);

    public void Add(TodoItem item) => _context.Todos.Add(item);

    public void Update(TodoItem item) => _context.Todos.Update(item);

    public void Delete(TodoItem item) => _context.Todos.Remove(item);

    public bool Save() => _context.SaveChanges() >= 0;
}