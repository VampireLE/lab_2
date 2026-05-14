using Lab.Part3.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab.Part3.Api.Data;

public sealed class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("User");
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Login).IsUnique();
        });
    }
}
