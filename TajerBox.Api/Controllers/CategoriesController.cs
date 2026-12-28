using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.Categories;
using TajerBox.Application.DTO.Category;
using TajerBox.Application.Interfaces;

namespace TajerBox.Api.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(
        CreateCategoryRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _categoryService.CreateAsync(request.Name, cancellationToken);

        if (result.Status == CreateCategoryStatus.DuplicateName)
        {
            return Conflict();
        }

        if (result.Status == CreateCategoryStatus.InvalidName)
        {
            return BadRequest();
        }

        return StatusCode(StatusCodes.Status201Created, result.Category);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        return Ok(categories);
    }
}
