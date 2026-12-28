using TajerBox.Application.Countries;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Tests.Application;

public class CountryServiceTests
{
    private static CountryService CreateService(FakeCountryRepository countries)
    {
        return new CountryService(countries, new FakeUnitOfWork());
    }

    [Fact]
    public async Task Creating_a_country_trims_the_name_and_stores_it()
    {
        var countries = new FakeCountryRepository();

        var result = await CreateService(countries).CreateAsync("  Egypt  ");

        Assert.Equal(CreateCountryStatus.Created, result.Status);
        Assert.NotNull(result.Country);
        Assert.Equal("Egypt", result.Country!.Name);
        Assert.Single(countries.Countries);
    }

    [Fact]
    public async Task An_empty_country_name_is_invalid()
    {
        var countries = new FakeCountryRepository();

        var result = await CreateService(countries).CreateAsync("   ");

        Assert.Equal(CreateCountryStatus.InvalidName, result.Status);
        Assert.Null(result.Country);
        Assert.Empty(countries.Countries);
    }

    [Fact]
    public async Task Deleting_a_country_removes_it()
    {
        var countries = new FakeCountryRepository(new Country("Egypt"));

        var deleted = await CreateService(countries).DeleteAsync(1);

        Assert.True(deleted);
        Assert.Empty(countries.Countries);
    }

    [Fact]
    public async Task Deleting_an_unknown_country_reports_it_missing()
    {
        var countries = new FakeCountryRepository();

        var deleted = await CreateService(countries).DeleteAsync(9);

        Assert.False(deleted);
    }

    private class FakeCountryRepository : ICountryRepository
    {
        private readonly List<Country> _countries;

        public FakeCountryRepository(params Country[] countries)
        {
            _countries = new List<Country>(countries);
        }

        public IReadOnlyList<Country> Countries => _countries;

        public void Remove(Country country)
        {
            _countries.Remove(country);
        }

        public Task<Country?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_countries.FirstOrDefault());
        }

        public Task<IReadOnlyList<Country>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Country>>(_countries);
        }

        public Task AddAsync(Country entity, CancellationToken cancellationToken = default)
        {
            _countries.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(Country entity)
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
