using FluentValidation;
using PermissionManagement.Application.Commands;

namespace PermissionManagement.Application.Validators;

public class ModifyPermissionCommandValidator : AbstractValidator<ModifyPermissionCommand>
{
    public ModifyPermissionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than zero");

        RuleFor(x => x.NombreEmpleado)
            .NotEmpty().WithMessage("NombreEmpleado is required")
            .MaximumLength(100).WithMessage("NombreEmpleado must not exceed 100 characters");

        RuleFor(x => x.ApellidoEmpleado)
            .NotEmpty().WithMessage("ApellidoEmpleado is required")
            .MaximumLength(100).WithMessage("ApellidoEmpleado must not exceed 100 characters");

        RuleFor(x => x.TipoPermiso)
            .GreaterThan(0).WithMessage("TipoPermiso must be greater than zero");

        RuleFor(x => x.FechaPermiso)
            .NotEmpty().WithMessage("FechaPermiso is required");
    }
}
