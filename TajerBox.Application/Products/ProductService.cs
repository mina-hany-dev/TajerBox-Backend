using TajerBox.Application.DTO.Product;
using TajerBox.Application.Interfaces;
using TajerBox.Application.Mapping;
using TajerBox.Domain.Entities;
using TajerBox.Domain.Interfaces;

namespace TajerBox.Application.Products;

public class ProductService : IProductService
{
    private const int MaxImages = 7;

    private readonly IProductRepository _products;
    private readonly IProductImgRepository _productImages;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository products,
        IProductImgRepository productImages,
        IUnitOfWork unitOfWork)
    {
        _products = products;
        _productImages = productImages;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateProductResult> CreateAsync(
        string name,
        decimal price,
        int storeId,
        IReadOnlyList<string> imageLinks,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = name?.Trim() ?? string.Empty;

        if (trimmedName.Length == 0)
        {
            return new CreateProductResult(CreateProductStatus.InvalidName, null);
        }

        if (price <= 0)
        {
            return new CreateProductResult(CreateProductStatus.InvalidPrice, null);
        }

        var links = imageLinks ?? Array.Empty<string>();

        if (links.Count > MaxImages)
        {
            return new CreateProductResult(CreateProductStatus.TooManyImages, null);
        }

        var trimmedLinks = new List<string>();

        foreach (var link in links)
        {
            var trimmedLink = link?.Trim() ?? string.Empty;

            if (trimmedLink.Length == 0)
            {
                return new CreateProductResult(CreateProductStatus.InvalidImageLink, null);
            }

            trimmedLinks.Add(trimmedLink);
        }

        var product = new Product(trimmedName, price, storeId);

        await _products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var images = new List<ProductImg>();

        foreach (var link in trimmedLinks)
        {
            var image = new ProductImg(link, product.Id);

            await _productImages.AddAsync(image, cancellationToken);
            images.Add(image);
        }

        if (images.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new CreateProductResult(CreateProductStatus.Created, Mapper.ToProductDetailsDto(product, images));
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _products.ListAsync(cancellationToken);

        return Mapper.ToProductDtos(products);
    }

    public async Task<ProductDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return null;
        }

        var images = await _productImages.ListByProductIdAsync(product.Id, cancellationToken);

        return Mapper.ToProductDetailsDto(product, images);
    }
}
