using Microsoft.EntityFrameworkCore;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Infrastructure.Persistence;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    private readonly TajerBoxDbContext _context;

    public CategoryRepository(TajerBoxDbContext context)
        : base(context)
    {
        _context = context;
    }

    public Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _context.Categories.FirstOrDefaultAsync(category => category.Name == name, cancellationToken);
    }
}
