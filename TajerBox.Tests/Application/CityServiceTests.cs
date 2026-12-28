using TajerBox.Application.Cities;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Tests.Application;

public class CityServiceTests
{
    private static CityService CreateService(FakeCityRepository cities, FakeCountryRepository countries)
    {
        return new CityService(cities, countries, new FakeUnitOfWork());
    }

    [Fact]
    public async Task Creating_a_city_trims_the_name_and_stores_it_under_its_country()
    {
        var cities = new FakeCityRepository();
        var countries = new FakeCountryRepository(new Country("Egypt"));

        var result = await CreateService(cities, countries).CreateAsync("  Cairo  ", 1);

        Assert.Equal(CreateCityStatus.Created, result.Status);
        Assert.NotNull(result.City);
        Assert.Equal("Cairo", result.City!.Name);
        Assert.Equal(1, result.City.CountryId);
        Assert.Single(cities.Cities);
    }

    [Fact]
    public async Task An_empty_city_name_is_invalid()
    {
        var cities = new FakeCityRepository();
        var countries = new FakeCountryRepository(new Country("Egypt"));

        var result = await CreateService(cities, countries).CreateAsync("   ", 1);

        Assert.Equal(CreateCityStatus.InvalidName, result.Status);
        Assert.Empty(cities.Cities);
    }

    [Fact]
    public async Task A_city_needs_an_existing_country()
    {
        var cities = new FakeCityRepository();

        var result = await CreateService(cities, new FakeCountryRepository()).CreateAsync("Cairo", 7);

        Assert.Equal(CreateCityStatus.CountryNotFound, result.Status);
        Assert.Null(result.City);
        Assert.Empty(cities.Cities);
    }

    [Fact]
    public async Task Deleting_a_city_removes_it()
    {
        var cities = new FakeCityRepository(new City("Cairo", 1));

        var deleted = await CreateService(cities, new FakeCountryRepository(new Country("Egypt")))
            .DeleteAsync(1);

        Assert.True(deleted);
        Assert.Empty(cities.Cities);
    }

    [Fact]
    public async Task Deleting_an_unknown_city_reports_it_missing()
    {
        var deleted = await CreateService(new FakeCityRepository(), new FakeCountryRepository())
            .DeleteAsync(4);

        Assert.False(deleted);
    }

    private class FakeCityRepository : ICityRepository
    {
        private readonly List<City> _cities;

        public FakeCityRepository(params City[] cities)
        {
            _cities = new List<City>(cities);
        }

        public IReadOnlyList<City> Cities => _cities;

        public void Remove(City city)
        {
            _cities.Remove(city);
        }

        public Task<City?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_cities.FirstOrDefault());
        }

        public Task<IReadOnlyList<City>> ListAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<City>>(_cities);
        }

        public Task AddAsync(City entity, CancellationToken cancellationToken = default)
        {
            _cities.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(City entity)
        {
        }
    }

    private class FakeCountryRepository : ICountryRepository
    {
        private readonly List<Country> _countries;

        public FakeCountryRepository(params Country[] countries)
        {
            _countries = new List<Country>(countries);
        }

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
