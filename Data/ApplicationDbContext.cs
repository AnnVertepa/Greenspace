using Greenspace.Models;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Plant> Plants { get; set; }
    public DbSet<CareEvent> CareEvents { get; set; }
    public DbSet<PlantTip> PlantTips { get; set; }
    public DbSet<PlantSpecies> PlantSpecies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Делаем Email уникальным (п. 6.6 из ТЗ)
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}