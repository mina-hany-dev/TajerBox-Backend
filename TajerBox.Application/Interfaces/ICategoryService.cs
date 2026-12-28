using TajerBox.Application.Categories;
using TajerBox.Application.DTO.Category;

namespace TajerBox.Application.Interfaces;

public interface ICategoryService
{
    Task<CreateCategoryResult> CreateAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
