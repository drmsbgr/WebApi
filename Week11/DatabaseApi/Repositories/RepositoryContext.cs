using Microsoft.EntityFrameworkCore;

namespace DatabaseApi.Repositories;

public class RepositoryContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public RepositoryContext(DbContextOptions options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var list = new List<Book>(){
            new() { Id = 1, Title = "Devlet", Price = 20.00M },
            new() { Id = 2, Title = "Ateşten Gömlek", Price = 15.50M },
            new() { Id = 3, Title = "Huzur", Price = 18.75M }
        };
        modelBuilder.Entity<Book>().HasData(list);
    }
}