using Microsoft.EntityFrameworkCore;
using SqliteDemo.Database.Entities;

namespace SqliteDemo.DataServices;

public class TestDbContext : DbContext
{

    public DbSet<TestEntity> Test { get; set; }

    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}
