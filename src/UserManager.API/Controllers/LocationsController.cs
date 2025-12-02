using Microsoft.AspNetCore.Mvc;
using UserManager.Application.Interfaces;

namespace UserManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly IUserService _userService;

    public LocationsController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Obtiene la lista de países.
    /// </summary>
    /// <returns>Lista de países.</returns>
    [HttpGet("countries")]
    public async Task<IActionResult> GetCountries()
    {
        var result = await _userService.GetCountriesAsync();
        return Ok(result);
    }

    /// <summary>
    /// Obtiene los departamentos de un país.
    /// </summary>
    /// <param name="countryId">Identificador del país.</param>
    /// <returns>Lista de departamentos.</returns>
    [HttpGet("countries/{countryId}/departments")]
    public async Task<IActionResult> GetDepartments(int countryId)
    {
        var result = await _userService.GetDepartmentsByCountryIdAsync(countryId);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene los municipios de un departamento.
    /// </summary>
    /// <param name="departmentId">Identificador del departamento.</param>
    /// <returns>Lista de municipios.</returns>
    [HttpGet("departments/{departmentId}/municipalities")]
    public async Task<IActionResult> GetMunicipalities(int departmentId)
    {
        var result = await _userService.GetMunicipalitiesByDepartmentIdAsync(departmentId);
        return Ok(result);
    }
}
