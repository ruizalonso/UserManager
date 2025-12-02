using System.Collections.Generic;
using System.Threading.Tasks;
using UserManager.Application.DTOs;
using UserManager.Domain.Common;

namespace UserManager.Application.Interfaces;

/// <summary>
/// Interfaz para el servicio de usuarios.
/// </summary>
public interface IUserService
{
    Task<Result<UserResponseDto>> CreateUserAsync(UserCreateDto userDto);
    Task<Result<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync();
    Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync();
    Task<Result<IReadOnlyList<DepartmentDto>>> GetDepartmentsByCountryIdAsync(int countryId);
    Task<Result<IReadOnlyList<MunicipalityDto>>> GetMunicipalitiesByDepartmentIdAsync(int departmentId);
    Task<Result<UserResponseDto>> UpdateUserAsync(int id, UserCreateDto userDto);
    Task<Result<bool>> DeleteUserAsync(int id);
}
