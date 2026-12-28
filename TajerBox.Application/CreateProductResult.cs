using TajerBox.Application.DTO.Product;

namespace TajerBox.Application.Products;

public class CreateProductResult
{
    public CreateProductResult(CreateProductStatus status, ProductDetailsDto? product)
    {
        Status = status;
        Product = product;
    }

    public CreateProductStatus Status { get; }

    public ProductDetailsDto? Product { get; }
}
