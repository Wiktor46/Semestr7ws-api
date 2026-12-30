using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Entities;

namespace Semestr7ws.Api.Data;

public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Callsign).IsUnique();
            entity.Property(u => u.Callsign).IsRequired().HasMaxLength(20);
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(60);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(60);
            entity.Property(u => u.Qth).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired().HasMaxLength(30);
        });
    }
}
