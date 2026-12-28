using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.DTO.Product;
using TajerBox.Application.Interfaces;
using TajerBox.Application.Products;

namespace TajerBox.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    [Authorize(Policy = "SellerOnly")]
    public async Task<ActionResult<ProductDetailsDto>> Create(
        CreateProductRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(
            request.Name,
            request.Price,
            request.StoreId,
            request.Images,
            cancellationToken);

        if (result.Status == CreateProductStatus.InvalidName)
        {
            return BadRequest();
        }

        if (result.Status == CreateProductStatus.InvalidPrice)
        {
            return BadRequest();
        }

        if (result.Status == CreateProductStatus.TooManyImages)
        {
            return BadRequest();
        }

        if (result.Status == CreateProductStatus.InvalidImageLink)
        {
            return BadRequest();
        }

        return StatusCode(StatusCodes.Status201Created, result.Product);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}
