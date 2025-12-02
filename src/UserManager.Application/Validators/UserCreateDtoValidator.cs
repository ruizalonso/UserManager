using FluentValidation;
using UserManager.Application.DTOs;

namespace UserManager.Application.Validators;

/// <summary>
/// Validador para la creación de usuarios.
/// </summary>
public class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder los 200 caracteres.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .Matches(@"^\+?[0-9]{7,15}$").WithMessage("El formato del teléfono no es válido.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("La dirección es obligatoria.");

        RuleFor(x => x.CountryId)
            .GreaterThan(0).WithMessage("El país es obligatorio.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("El departamento es obligatorio.");

        RuleFor(x => x.MunicipalityId)
            .GreaterThan(0).WithMessage("El municipio es obligatorio.");
    }
}
