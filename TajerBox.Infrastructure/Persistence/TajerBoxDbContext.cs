using Microsoft.EntityFrameworkCore;
using TajerBox.Domain.Entities;

namespace TajerBox.Infrastructure.Persistence;

/// <summary>
/// The database context. The entity sets below are the tables the domain defines; table-level
/// configuration is added as the columns are settled.
/// </summary>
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

        // Seller carries exactly the columns of User, so both live in the one table and the
        // discriminator says which kind of account a row is.
        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<User>("User")
            .HasValue<Seller>("Seller");
    }
}
