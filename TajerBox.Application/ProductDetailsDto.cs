namespace TajerBox.Application.DTO.Product;

public class ProductDetailsDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public IReadOnlyList<ProductImgDto> Images { get; init; } = Array.Empty<ProductImgDto>();
}
