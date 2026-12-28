using TajerBox.Application.Categories;

namespace TajerBox.Application.Interfaces;

public interface ICategoryService
{
    Task<CreateCategoryResult> CreateAsync(string name, CancellationToken cancellationToken = default);
}
