using TodoApi.Models;

namespace TodoApi.Repositories;

public interface ITodoRepository
{
    IEnumerable<TodoItem> GetAll();
    TodoItem? GetById(int id);
    void Add(TodoItem item);
    void Update(TodoItem item);
    void Delete(TodoItem item);
    bool Save();
}