using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class TodoController : ControllerBase
{
    private readonly ITodoRepository _repo;

    public TodoController(ITodoRepository repo) => _repo = repo;

    [HttpGet]
    public ActionResult<IEnumerable<TodoItem>> GetTodos() => Ok(_repo.GetAll());

    [HttpGet("{id:int}", Name = "GetTodoById")]
    public ActionResult<TodoItem> GetTodo(int id)
    {
        var item = _repo.GetById(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public ActionResult<TodoItem> CreateTodo([FromBody] TodoItem item)
    {
        _repo.Add(item);
        _repo.Save();
        return CreatedAtRoute("GetTodoById", new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateTodo(int id, [FromBody] TodoItem updatedItem)
    {
        var existing = _repo.GetById(id);
        if (existing == null) return NotFound();

        existing.Title = updatedItem.Title;
        existing.IsCompleted = updatedItem.IsCompleted;

        _repo.Update(existing);
        _repo.Save();
        return NoContent();
    }

    [HttpGet("search/{keyword:alpha}")]
    public ActionResult<IEnumerable<TodoItem>> SearchTodos(string keyword)
    {
        var results = _repo.GetAll()
            .Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        return Ok(results);
    }
}