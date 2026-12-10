using Microsoft.EntityFrameworkCore;
using Task = To_do.Models.Task;

namespace To_do.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Task> Tasks { get; set; } = null!;
}