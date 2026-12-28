using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajerBox.Application.Countries;
using TajerBox.Application.DTO.Country;
using TajerBox.Application.Interfaces;

namespace TajerBox.Api.Controllers;

[ApiController]
[Route("api/countries")]
[Authorize]
public class CountriesController : ControllerBase
{
    private readonly ICountryService _countryService;

    public CountriesController(ICountryService countryService)
    {
        _countryService = countryService;
    }

    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create(
        CreateCountryRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _countryService.CreateAsync(request.Name, cancellationToken);

        if (result.Status == CreateCountryStatus.InvalidName)
        {
            return BadRequest();
        }

        return StatusCode(StatusCodes.Status201Created, result.Country);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _countryService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
