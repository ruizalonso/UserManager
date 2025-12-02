using AutoMapper;
using FluentValidation;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManager.Application.DTOs;
using UserManager.Application.Interfaces;
using UserManager.Domain.Common;
using UserManager.Domain.Entities;
using UserManager.Domain.Interfaces;

namespace UserManager.Application.Services;

/// <summary>
/// Implementación del servicio de usuarios.
/// </summary>
public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<UserCreateDto> _validator;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<UserCreateDto> validator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<Result<UserResponseDto>> CreateUserAsync(UserCreateDto userDto)
    {
        var validationResult = await _validator.ValidateAsync(userDto);
        if (!validationResult.IsValid)
        {
            return Result<UserResponseDto>.Failure(string.Join(", ", validationResult.Errors));
        }

        // Validar existencia de geografía
        if (!await _unitOfWork.Parametrics.CountryExistsAsync(userDto.CountryId))
            return Result<UserResponseDto>.Failure("El país no existe.");

        if (!await _unitOfWork.Parametrics.DepartmentExistsAsync(userDto.DepartmentId, userDto.CountryId))
            return Result<UserResponseDto>.Failure("El departamento no existe o no pertenece al país.");

        if (!await _unitOfWork.Parametrics.MunicipalityExistsAsync(userDto.MunicipalityId, userDto.DepartmentId))
            return Result<UserResponseDto>.Failure("El municipio no existe o no pertenece al departamento.");

        var userEntity = _mapper.Map<User>(userDto);
        var userId = await _unitOfWork.Users.AddAsync(userEntity);
        
        // Recuperar el usuario creado para devolverlo completo (aunque podríamos simplemente devolver el DTO + ID)
        // Pero para ser consistentes con lo que se guardó:
        var createdUser = await _unitOfWork.Users.GetByIdAsync(userId);
        var responseDto = _mapper.Map<UserResponseDto>(createdUser);

        return Result<UserResponseDto>.Success(responseDto);
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        var userDtos = _mapper.Map<IReadOnlyList<UserResponseDto>>(users);
        return Result<IReadOnlyList<UserResponseDto>>.Success(userDtos);
    }

    public async Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync()
    {
        var countries = await _unitOfWork.Parametrics.GetCountriesAsync();
        return Result<IReadOnlyList<CountryDto>>.Success(_mapper.Map<IReadOnlyList<CountryDto>>(countries));
    }

    public async Task<Result<IReadOnlyList<DepartmentDto>>> GetDepartmentsByCountryIdAsync(int countryId)
    {
        var departments = await _unitOfWork.Parametrics.GetDepartmentsByCountryIdAsync(countryId);
        return Result<IReadOnlyList<DepartmentDto>>.Success(_mapper.Map<IReadOnlyList<DepartmentDto>>(departments));
    }

    public async Task<Result<IReadOnlyList<MunicipalityDto>>> GetMunicipalitiesByDepartmentIdAsync(int departmentId)
    {
        var municipalities = await _unitOfWork.Parametrics.GetMunicipalitiesByDepartmentIdAsync(departmentId);
        return Result<IReadOnlyList<MunicipalityDto>>.Success(_mapper.Map<IReadOnlyList<MunicipalityDto>>(municipalities));
    }
    public async Task<Result<UserResponseDto>> UpdateUserAsync(int id, UserCreateDto userDto)
    {
        var validationResult = await _validator.ValidateAsync(userDto);
        if (!validationResult.IsValid)
        {
            return Result<UserResponseDto>.Failure(string.Join(", ", validationResult.Errors));
        }

        // Validar existencia de geografía
        if (!await _unitOfWork.Parametrics.CountryExistsAsync(userDto.CountryId))
            return Result<UserResponseDto>.Failure("El país no existe.");

        if (!await _unitOfWork.Parametrics.DepartmentExistsAsync(userDto.DepartmentId, userDto.CountryId))
            return Result<UserResponseDto>.Failure("El departamento no existe o no pertenece al país.");

        if (!await _unitOfWork.Parametrics.MunicipalityExistsAsync(userDto.MunicipalityId, userDto.DepartmentId))
            return Result<UserResponseDto>.Failure("El municipio no existe o no pertenece al departamento.");

        var userEntity = _mapper.Map<User>(userDto);
        userEntity.Id = id;

        // Verificar si el usuario existe antes de actualizar (opcional, pero recomendable)
        var existingUser = await _unitOfWork.Users.GetByIdAsync(id);
        if (existingUser == null)
            return Result<UserResponseDto>.Failure("El usuario no existe.");

        await _unitOfWork.Users.UpdateAsync(userEntity);

        var updatedUser = await _unitOfWork.Users.GetByIdAsync(id);
        var responseDto = _mapper.Map<UserResponseDto>(updatedUser);

        return Result<UserResponseDto>.Success(responseDto);
    }

    public async Task<Result<bool>> DeleteUserAsync(int id)
    {
        var existingUser = await _unitOfWork.Users.GetByIdAsync(id);
        if (existingUser == null)
            return Result<bool>.Failure("El usuario no existe.");

        await _unitOfWork.Users.DeleteAsync(id);
        return Result<bool>.Success(true);
    }
}
