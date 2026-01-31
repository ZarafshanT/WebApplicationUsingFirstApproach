using Microsoft.EntityFrameworkCore;
using WebApplicationUsingFirstApproach.Models;

namespace WebApplicationUsingFirstApproach.Data
{
    public class TodoListContext : DbContext
    {
        public TodoListContext(DbContextOptions<TodoListContext> options)
            : base(options)
        {
        }

        public DbSet<TodoItem> TodoItems { get; set; }
    }
}
