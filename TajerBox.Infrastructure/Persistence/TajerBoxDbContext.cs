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

    public DbSet<Country> Countries => Set<Country>();

    public DbSet<City> Cities => Set<City>();

    public DbSet<StoreDetails> StoreDetails => Set<StoreDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(order =>
        {
            order.Property(item => item.TotalPrice).HasPrecision(18, 2);
            order.HasOne(item => item.Cart)
                .WithMany()
                .HasForeignKey(item => item.CartId);
        });

        modelBuilder.Entity<CartItem>(cartItem =>
        {
            cartItem.HasOne(item => item.Cart)
                .WithMany()
                .HasForeignKey(item => item.CartId);

            cartItem.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId);
        });

        modelBuilder.Entity<Cart>()
            .HasOne(cart => cart.User)
            .WithMany()
            .HasForeignKey(cart => cart.UserId);

        modelBuilder.Entity<Product>(product =>
        {
            product.Property(item => item.Price).HasPrecision(18, 2);
            product.HasOne(item => item.Store)
                .WithMany()
                .HasForeignKey(item => item.StoreId);
        });

        modelBuilder.Entity<ProductImg>()
            .HasOne(productImg => productImg.Product)
            .WithMany()
            .HasForeignKey(productImg => productImg.ProductId);

        modelBuilder.Entity<Shipping>(shipping =>
        {
            shipping.Property(item => item.Price).HasPrecision(18, 2);
            shipping.HasOne(item => item.Store)
                .WithMany()
                .HasForeignKey(item => item.StoreId);
            shipping.HasOne(item => item.City)
                .WithMany()
                .HasForeignKey(item => item.CityId);
        });

        modelBuilder.Entity<City>()
            .HasOne(city => city.Country)
            .WithMany()
            .HasForeignKey(city => city.CountryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StoreDetails>()
            .HasOne(details => details.Store)
            .WithMany()
            .HasForeignKey(details => details.StoreId);

        modelBuilder.Entity<SocialMedia>()
            .HasOne(socialMedia => socialMedia.Store)
            .WithMany()
            .HasForeignKey(socialMedia => socialMedia.StoreId);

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
