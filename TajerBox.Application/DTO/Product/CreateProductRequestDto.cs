namespace TajerBox.Application.DTO.Product;

public class CreateProductRequestDto
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StoreId { get; set; }

    public List<string> Images { get; set; } = new();
}
