using FluentValidation;
using N5Challenge.Application.DTOs;

namespace N5Challenge.Application.Features.Permissions.Validators
{
    public class CreatePermissionDtoValidator : AbstractValidator<CreatePermissionDto>
    {
        public CreatePermissionDtoValidator()
        {
            RuleFor(p => p.NombreEmpleado)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .Must(x => x != null && x.Trim().Length >= 3).WithMessage("{PropertyName} must be at least 3 characters.")
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.ApellidoEmpleado)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .Must(x => x != null && x.Trim().Length >= 3).WithMessage("{PropertyName} must be at least 3 characters.")
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.TipoPermiso)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(p => p.FechaPermiso)
                .NotEmpty().WithMessage("{PropertyName} is required.");
        }
    }

    public class UpdatePermissionDtoValidator : AbstractValidator<UpdatePermissionDto>
    {
        public UpdatePermissionDtoValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(p => p.NombreEmpleado)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .Must(x => x != null && x.Trim().Length >= 3).WithMessage("{PropertyName} must be at least 3 characters.")
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.ApellidoEmpleado)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .Must(x => x != null && x.Trim().Length >= 3).WithMessage("{PropertyName} must be at least 3 characters.")
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.TipoPermiso)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(p => p.FechaPermiso)
                .NotEmpty().WithMessage("{PropertyName} is required.");
        }
    }
}