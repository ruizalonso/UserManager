using Microsoft.AspNetCore.Mvc;
using UserManager.Application.DTOs;
using UserManager.Application.Interfaces;

namespace UserManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Crea un nuevo usuario.
    /// </summary>
    /// <param name="userDto">Datos del usuario a crear.</param>
    /// <returns>El usuario creado.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userDto)
    {
        var result = await _userService.CreateUserAsync(userDto);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return CreatedAtAction(nameof(CreateUser), result.Value);
    }

    /// <summary>
    /// Obtiene todos los usuarios.
    /// </summary>
    /// <returns>Lista de usuarios.</returns>
    /// <summary>
    /// Obtiene todos los usuarios.
    /// </summary>
    /// <returns>Lista de usuarios.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _userService.GetAllUsersAsync();
        return Ok(result);
    }

    /// <summary>
    /// Actualiza un usuario existente.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <param name="userDto">Datos actualizados del usuario.</param>
    /// <returns>El usuario actualizado.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserCreateDto userDto)
    {
        var result = await _userService.UpdateUserAsync(id, userDto);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result.Value);
    }

    /// <summary>
    /// Elimina un usuario.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <returns>Resultado de la operación.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
