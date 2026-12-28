using TajerBox.Application.DTO.Category;

namespace TajerBox.Application.Categories;

public class CreateCategoryResult
{
    public CreateCategoryResult(CreateCategoryStatus status, CategoryDto? category)
    {
        Status = status;
        Category = category;
    }

    public CreateCategoryStatus Status { get; }

    public CategoryDto? Category { get; }
}
