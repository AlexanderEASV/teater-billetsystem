using Microsoft.EntityFrameworkCore;
using Teater.Api.Entities;

namespace Teater.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Sal> Sale => Set<Sal>();
    public DbSet<Plads> Pladser => Set<Plads>();
    public DbSet<Forestilling> Forestillinger => Set<Forestilling>();
    public DbSet<Opforelse> Opforelser => Set<Opforelse>();
    public DbSet<Bestilling> Bestillinger => Set<Bestilling>();
    public DbSet<BestiltPlads> Bestillingspladser => Set<BestiltPlads>();
    public DbSet<Medarbejder> Medarbejdere => Set<Medarbejder>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BestiltPlads>()
            .HasIndex(bp => new { bp.OpforelseId, bp.PladsId })
            .IsUnique();

        modelBuilder.Entity<BestiltPlads>()
            .HasOne(bp => bp.Opforelse)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<BestiltPlads>()
            .HasOne(bp => bp.Plads)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}