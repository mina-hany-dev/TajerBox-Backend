using TajerBox.Application.Products;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Tests.Application;

public class ProductServiceTests
{
    private static ProductService CreateService(
        FakeProductRepository products,
        FakeProductImgRepository images)
    {
        return new ProductService(products, images, new FakeUnitOfWork());
    }

    [Fact]
    public async Task Creating_a_product_trims_the_name_and_stores_its_images()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync(
            "  T-Shirt  ",
            199.99m,
            6,
            [" https://cdn.example.com/one.png ", "https://cdn.example.com/two.png"]);

        Assert.Equal(CreateProductStatus.Created, result.Status);
        Assert.NotNull(result.Product);
        Assert.Equal("T-Shirt", result.Product!.Name);
        Assert.Equal(199.99m, result.Product.Price);
        Assert.Equal(2, result.Product.Images.Count);
        Assert.Equal(6, products.Products[0].StoreId);
        Assert.Equal("https://cdn.example.com/one.png", result.Product.Images[0].ImgLink);
        Assert.Single(products.Products);
        Assert.Equal(2, images.Images.Count);
    }

    [Fact]
    public async Task Seven_images_are_accepted()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync(
            "T-Shirt",
            199.99m,
            6,
            ["a.png", "b.png", "c.png", "d.png", "e.png", "f.png", "g.png"]);

        Assert.Equal(CreateProductStatus.Created, result.Status);
        Assert.Equal(7, result.Product!.Images.Count);
        Assert.Equal(7, images.Images.Count);
    }

    [Fact]
    public async Task An_eighth_image_is_rejected_and_nothing_is_stored()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync(
            "T-Shirt",
            199.99m,
            6,
            ["a.png", "b.png", "c.png", "d.png", "e.png", "f.png", "g.png", "h.png"]);

        Assert.Equal(CreateProductStatus.TooManyImages, result.Status);
        Assert.Null(result.Product);
        Assert.Empty(products.Products);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task A_product_without_images_is_accepted()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync("T-Shirt", 199.99m, 6, []);

        Assert.Equal(CreateProductStatus.Created, result.Status);
        Assert.Empty(result.Product!.Images);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task A_price_of_zero_is_invalid()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync("T-Shirt", 0m, 6, ["a.png"]);

        Assert.Equal(CreateProductStatus.InvalidPrice, result.Status);
        Assert.Empty(products.Products);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task A_negative_price_is_invalid()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync("T-Shirt", -5m, 6, ["a.png"]);

        Assert.Equal(CreateProductStatus.InvalidPrice, result.Status);
        Assert.Empty(products.Products);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task An_empty_name_is_invalid()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync("   ", 199.99m, 6, ["a.png"]);

        Assert.Equal(CreateProductStatus.InvalidName, result.Status);
        Assert.Empty(products.Products);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task An_empty_image_link_is_invalid()
    {
        var products = new FakeProductRepository();
        var images = new FakeProductImgRepository();

        var result = await CreateService(products, images).CreateAsync(
            "T-Shirt",
            199.99m,
            6,
            ["a.png", "   "]);

        Assert.Equal(CreateProductStatus.InvalidImageLink, result.Status);
        Assert.Empty(products.Products);
        Assert.Empty(images.Images);
    }

    [Fact]
    public async Task Getting_a_product_returns_it_with_its_images()
    {
        var product = new Product("T-Shirt", 199.99m, 6);
        var products = new FakeProductRepository(product);
        var images = new FakeProductImgRepository(
            new ProductImg("https://cdn.example.com/one.png", product.Id));

        var result = await CreateService(products, images).GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal("T-Shirt", result!.Name);
        Assert.Single(result.Images);
        Assert.Equal("https://cdn.example.com/one.png", result.Images[0].ImgLink);
    }

    [Fact]
    public async Task Getting_an_unknown_product_returns_nothing()
    {
        var result = await CreateService(new FakeProductRepository(), new FakeProductImgRepository())
            .GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task Listing_returns_every_product()
    {
        var products = new FakeProductRepository(
            new Product("T-Shirt", 199.99m, 6),
            new Product("Hoodie", 349.00m, 6));

        var result = await CreateService(products, new FakeProductImgRepository()).GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, product => product.Name == "T-Shirt");
        Assert.Contains(result, product => product.Name == "Hoodie");
    }

    [Fact]
    public async Task Listing_an_empty_table_returns_no_products()
    {
        var result = await CreateService(new FakeProductRepository(), new FakeProductImgRepository())
            .GetAllAsync();

        Assert.Empty(result);
    }

    private class FakeProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public FakeProductRepository(params Product[] products)
        {
            _products = new List<Product>(products);
        }

        public IReadOnlyList<Product> Products => _products;

        public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_products.FirstOrDefault(product => product.Id == id));
        }

        public Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Product>>(_products);
        }

        public Task AddAsync(Product entity, CancellationToken cancellationToken = default)
        {
            _products.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(Product entity)
        {
        }
    }

    private class FakeProductImgRepository : IProductImgRepository
    {
        private readonly List<ProductImg> _images;

        public FakeProductImgRepository(params ProductImg[] images)
        {
            _images = new List<ProductImg>(images);
        }

        public IReadOnlyList<ProductImg> Images => _images;

        public Task<IReadOnlyList<ProductImg>> ListByProductIdAsync(
            int productId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<ProductImg>>(
                _images.Where(image => image.ProductId == productId).ToList());
        }

        public Task<ProductImg?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_images.FirstOrDefault(image => image.Id == id));
        }

        public Task<IReadOnlyList<ProductImg>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<ProductImg>>(_images);
        }

        public Task AddAsync(ProductImg entity, CancellationToken cancellationToken = default)
        {
            _images.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(ProductImg entity)
        {
        }
    }

    private class FakeUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }

        public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
