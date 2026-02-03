using Microsoft.EntityFrameworkCore;

namespace SimpleStore.Entities.Contexts;

public class AppDbContext:DbContext
{
    public DbSet<Product> Products { get; set; } // Represents the "Products" table
     
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}
