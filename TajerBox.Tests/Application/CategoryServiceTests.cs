using TajerBox.Application.Categories;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Tests.Application;

public class CategoryServiceTests
{
    private static CategoryService CreateService(FakeCategoryRepository categories)
    {
        return new CategoryService(categories, new FakeUnitOfWork());
    }

    [Fact]
    public async Task Creating_a_category_trims_the_name_and_stores_it()
    {
        var categories = new FakeCategoryRepository();

        var result = await CreateService(categories).CreateAsync("  Fashion  ");

        Assert.Equal(CreateCategoryStatus.Created, result.Status);
        Assert.NotNull(result.Category);
        Assert.Equal("Fashion", result.Category!.Name);
        Assert.NotEqual(default, result.Category.CreatedAt);
        Assert.Single(categories.Categories);
    }

    [Fact]
    public async Task A_duplicate_name_is_rejected_ignoring_case()
    {
        var categories = new FakeCategoryRepository(new Category("Fashion"));

        var result = await CreateService(categories).CreateAsync("fashion");

        Assert.Equal(CreateCategoryStatus.DuplicateName, result.Status);
        Assert.Null(result.Category);
        Assert.Single(categories.Categories);
    }

    [Fact]
    public async Task An_empty_name_is_invalid()
    {
        var categories = new FakeCategoryRepository();

        var result = await CreateService(categories).CreateAsync("   ");

        Assert.Equal(CreateCategoryStatus.InvalidName, result.Status);
        Assert.Empty(categories.Categories);
    }


    [Fact]
    public async Task Listing_returns_every_category()
    {
        var categories = new FakeCategoryRepository(new Category("Fashion"), new Category("Food"));

        var result = await CreateService(categories).GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, category => category.Name == "Fashion");
        Assert.Contains(result, category => category.Name == "Food");
    }

    [Fact]
    public async Task Listing_an_empty_table_returns_no_categories()
    {
        var categories = new FakeCategoryRepository();

        var result = await CreateService(categories).GetAllAsync();

        Assert.Empty(result);
    }

    private class FakeCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories;

        public FakeCategoryRepository(params Category[] categories)
        {
            _categories = new List<Category>(categories);
        }

        public IReadOnlyList<Category> Categories => _categories;

        public Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_categories.FirstOrDefault(
                category => string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_categories.FirstOrDefault());
        }

        public Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Category>>(_categories);
        }

        public Task AddAsync(Category entity, CancellationToken cancellationToken = default)
        {
            _categories.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(Category entity)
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
