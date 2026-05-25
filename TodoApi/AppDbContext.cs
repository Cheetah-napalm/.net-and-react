using Microsoft.EntityFrameworkCore;

using TodoApi;
using TodoApi.Models;

namespace TodoApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TodoItem> Todos => Set<TodoItem>();
}