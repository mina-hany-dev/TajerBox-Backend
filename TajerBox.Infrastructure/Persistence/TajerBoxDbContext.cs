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

    public DbSet<Shipping> Shipping => Set<Shipping>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductImg> ProductImgs => Set<ProductImg>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(order =>
        {
            order.Property(item => item.TotalPrice).HasPrecision(18, 2);
            order.HasOne<Cart>()
                .WithMany()
                .HasForeignKey(item => item.CartId);
        });

        modelBuilder.Entity<Cart>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(cart => cart.UserId);

        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductImg>()
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(productImg => productImg.ProductId);

        modelBuilder.Entity<Shipping>(shipping =>
        {
            shipping.Property(item => item.Price).HasPrecision(18, 2);
            shipping.HasOne<Store>()
                .WithMany()
                .HasForeignKey(item => item.StoreId);
        });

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
