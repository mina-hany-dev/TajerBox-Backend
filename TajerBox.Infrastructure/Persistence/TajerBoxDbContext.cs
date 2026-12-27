using Microsoft.EntityFrameworkCore;
using TajerBox.Domain.Entities;

namespace TajerBox.Infrastructure.Persistence;

public class TajerBoxDbContext : DbContext
{
    public TajerBoxDbContext(DbContextOptions<TajerBoxDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Seller> Sellers => Set<Seller>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<User>("User")
            .HasValue<Seller>("Seller");
    }
}
