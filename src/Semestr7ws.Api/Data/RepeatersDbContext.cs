using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Entities;

namespace Semestr7ws.Api.Data;

public class RepeatersDbContext : DbContext
{
    public RepeatersDbContext(DbContextOptions<RepeatersDbContext> options) : base(options)
    {
    }

    public DbSet<Repeater> Repeaters => Set<Repeater>();
    public DbSet<RepeaterProposal> RepeaterProposals => Set<RepeaterProposal>();
    public DbSet<RepeaterQso> RepeaterQsos => Set<RepeaterQso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Repeater>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.Callsign);
            entity.Property(r => r.Callsign).IsRequired().HasMaxLength(20);
            entity.Property(r => r.Mode).IsRequired().HasMaxLength(20);
            entity.Property(r => r.Band).IsRequired().HasMaxLength(10);
            entity.Property(r => r.Status).IsRequired().HasMaxLength(20);
            entity.Property(r => r.Qth).IsRequired().HasMaxLength(100);

            entity.HasMany(r => r.Qsos)
                  .WithOne(q => q.Repeater)
                  .HasForeignKey(q => q.RepeaterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RepeaterProposal>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Callsign).IsRequired().HasMaxLength(20);
            entity.Property(p => p.SubmittedByCallsign).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Status).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<RepeaterQso>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.Property(q => q.UserCallsign).IsRequired().HasMaxLength(20);
            entity.HasIndex(q => q.RepeaterId);
            entity.HasIndex(q => q.UserCallsign);
        });
    }
}
