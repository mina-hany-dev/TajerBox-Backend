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

    public DbSet<Admin> Admins => Set<Admin>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<StoreSettings> StoreSettings => Set<StoreSettings>();

    public DbSet<SocialMedia> SocialMedia => Set<SocialMedia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasIndex(category => category.Name)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<User>("User")
            .HasValue<Seller>("Seller")
            .HasValue<Admin>("Admin");
    }
}
