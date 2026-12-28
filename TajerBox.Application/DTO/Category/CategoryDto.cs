using CategoryEntity = TajerBox.Domain.Entities.Category;

namespace TajerBox.Application.DTO.Category;

public class CategoryDto
{
    public CategoryDto(CategoryEntity category)
    {
        Id = category.Id;
        Name = category.Name;
        CreatedAt = category.CreatedAt;
    }

    public int Id { get; }

    public string Name { get; }

    public DateTime CreatedAt { get; }
}
