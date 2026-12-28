using TajerBox.Application.Mapping;
using TajerBox.Application.DTO.Category;
using TajerBox.Application.Interfaces;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Application.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCategoryResult> CreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmedName = name?.Trim() ?? string.Empty;

        if (trimmedName.Length == 0)
        {
            return new CreateCategoryResult(CreateCategoryStatus.InvalidName, null);
        }

        var existing = await _categories.GetByNameAsync(trimmedName, cancellationToken);

        if (existing is not null)
        {
            return new CreateCategoryResult(CreateCategoryStatus.DuplicateName, null);
        }

        var category = new Category(trimmedName);

        await _categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateCategoryResult(CreateCategoryStatus.Created, Mapper.ToCategoryDto(category));
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categories.ListAsync(cancellationToken);

        return Mapper.ToCategoryDtos(categories);
    }
}
