using TajerBox.Application.DTO.Product;
using TajerBox.Application.Products;

namespace TajerBox.Application.Interfaces;

public interface IProductService
{
    Task<CreateProductResult> CreateAsync(
        string name,
        decimal price,
        int storeId,
        IReadOnlyList<string> imageLinks,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProductDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
