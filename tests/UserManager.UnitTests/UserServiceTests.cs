using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using UserManager.Application.DTOs;
using UserManager.Application.Services;
using UserManager.Domain.Entities;
using UserManager.Domain.Interfaces;
using Xunit;

namespace UserManager.UnitTests;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IValidator<UserCreateDto>> _validatorMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IValidator<UserCreateDto>>();
        _userService = new UserService(_unitOfWorkMock.Object, _mapperMock.Object, _validatorMock.Object);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnSuccess_WhenDataIsValid()
    {
        // Arrange
        var userDto = new UserCreateDto { Name = "Test", CountryId = 1, DepartmentId = 1, MunicipalityId = 1 };
        var userEntity = new User { Id = 1, Name = "Test" };
        var userResponse = new UserResponseDto { Id = 1, Name = "Test" };

        _validatorMock.Setup(v => v.ValidateAsync(userDto, default)).ReturnsAsync(new ValidationResult());
        
        _unitOfWorkMock.Setup(u => u.Parametrics.CountryExistsAsync(1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.DepartmentExistsAsync(1, 1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.MunicipalityExistsAsync(1, 1)).ReturnsAsync(true);

        _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(userEntity);
        _unitOfWorkMock.Setup(u => u.Users.AddAsync(userEntity)).ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.Users.GetByIdAsync(1)).ReturnsAsync(userEntity);
        _mapperMock.Setup(m => m.Map<UserResponseDto>(userEntity)).Returns(userResponse);

        // Act
        var result = await _userService.CreateUserAsync(userDto);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(userResponse);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnFailure_WhenCountryDoesNotExist()
    {
        // Arrange
        var userDto = new UserCreateDto { Name = "Test", CountryId = 99 };
        _validatorMock.Setup(v => v.ValidateAsync(userDto, default)).ReturnsAsync(new ValidationResult());
        _unitOfWorkMock.Setup(u => u.Parametrics.CountryExistsAsync(99)).ReturnsAsync(false);

        // Act
        var result = await _userService.CreateUserAsync(userDto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("El país no existe");
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnFailure_WhenValidationFails()
    {
        // Arrange
        var userDto = new UserCreateDto();
        var validationFailure = new ValidationFailure("Name", "Name is required");
        _validatorMock.Setup(v => v.ValidateAsync(userDto, default))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        // Act
        var result = await _userService.CreateUserAsync(userDto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Name is required");
    }
    [Fact]
    public async Task UpdateUserAsync_ShouldReturnSuccess_WhenDataIsValid()
    {
        // Arrange
        int userId = 1;
        var userDto = new UserCreateDto { Name = "Updated", CountryId = 1, DepartmentId = 1, MunicipalityId = 1 };
        var userEntity = new User { Id = userId, Name = "Updated" };
        var userResponse = new UserResponseDto { Id = userId, Name = "Updated" };

        _validatorMock.Setup(v => v.ValidateAsync(userDto, default)).ReturnsAsync(new ValidationResult());
        _unitOfWorkMock.Setup(u => u.Parametrics.CountryExistsAsync(1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.DepartmentExistsAsync(1, 1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.MunicipalityExistsAsync(1, 1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync(userEntity);
        _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(userEntity);
        _unitOfWorkMock.Setup(u => u.Users.UpdateAsync(userEntity)).ReturnsAsync(true);
        _mapperMock.Setup(m => m.Map<UserResponseDto>(userEntity)).Returns(userResponse);

        // Act
        var result = await _userService.UpdateUserAsync(userId, userDto);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(userResponse);
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        int userId = 99;
        var userDto = new UserCreateDto { Name = "Updated", CountryId = 1, DepartmentId = 1, MunicipalityId = 1 };
        
        _validatorMock.Setup(v => v.ValidateAsync(userDto, default)).ReturnsAsync(new ValidationResult());
        _unitOfWorkMock.Setup(u => u.Parametrics.CountryExistsAsync(1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.DepartmentExistsAsync(1, 1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Parametrics.MunicipalityExistsAsync(1, 1)).ReturnsAsync(true);
        _unitOfWorkMock.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync((User?)null);
        _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(new User());

        // Act
        var result = await _userService.UpdateUserAsync(userId, userDto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("El usuario no existe");
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnSuccess_WhenUserExists()
    {
        // Arrange
        int userId = 1;
        _unitOfWorkMock.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync(new User { Id = userId });
        _unitOfWorkMock.Setup(u => u.Users.DeleteAsync(userId)).ReturnsAsync(true);

        // Act
        var result = await _userService.DeleteUserAsync(userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        int userId = 99;
        _unitOfWorkMock.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeleteUserAsync(userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("El usuario no existe");
    }
}
