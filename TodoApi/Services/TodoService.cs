using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

using TodoApi; 
using TodoApi.Models; 

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext _context;

    public TodoService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<TodoItem> GetAll() 
    {
        return _context.Todos.ToList();
    }

    public TodoItem? GetById(int id) 
    {
        return _context.Todos.Find(id);
    }

    public TodoItem Create(TodoItem item)
    {
        _context.Todos.Add(item);
        _context.SaveChanges(); 
        return item;
    }

    public bool Update(int id, TodoItem updatedItem)
    {
        TodoItem? existingItem = _context.Todos.Find(id);
        if (existingItem == null) return false;

        existingItem.Title = updatedItem.Title;
        existingItem.IsCompleted = updatedItem.IsCompleted;

        _context.SaveChanges(); 
        return true;
    }

    public bool Delete(int id)
    {
        TodoItem? item = _context.Todos.Find(id);
        if (item == null) return false;

        _context.Todos.Remove(item);
        _context.SaveChanges(); 
        return true;
    }
}