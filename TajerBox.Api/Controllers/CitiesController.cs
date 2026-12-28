using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.Cities;
using TajerBox.Application.DTO.City;
using TajerBox.Application.Interfaces;

namespace TajerBox.Api.Controllers;

[ApiController]
[Route("api/cities")]
[Authorize]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpPost]
    public async Task<ActionResult<CityDto>> Create(
        CreateCityRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _cityService.CreateAsync(request.Name, request.CountryId, cancellationToken);

        if (result.Status == CreateCityStatus.InvalidName)
        {
            return BadRequest();
        }

        if (result.Status == CreateCityStatus.CountryNotFound)
        {
            return BadRequest();
        }

        return StatusCode(StatusCodes.Status201Created, result.City);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _cityService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
