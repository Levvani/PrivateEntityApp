using PrivateEntityApp.Models;
using Microsoft.EntityFrameworkCore;

namespace PrivateEntityApp.Data;

public class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<PrivateEntity>  PrivateEntities { get; set; }
    public DbSet<RelatedEntity>  RelatedEntities { get; set; }
    public DbSet<PhoneNumber> PhoneNumbers { get; set; }
    public DbSet<City> Cities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Tbilisi" },
            new City { Id = 2, Name = "Batumi" },
            new City { Id = 3, Name = "Kutaisi" },
            new City { Id = 4, Name = "Rustavi" }
        );
    }
}