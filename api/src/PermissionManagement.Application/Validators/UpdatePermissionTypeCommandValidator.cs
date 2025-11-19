using FluentValidation;
using PermissionManagement.Application.Commands;

namespace PermissionManagement.Application.Validators;

public class UpdatePermissionTypeCommandValidator : AbstractValidator<UpdatePermissionTypeCommand>
{
    public UpdatePermissionTypeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Descripcion is required")
            .MaximumLength(200).WithMessage("Descripcion cannot exceed 200 characters");
    }
}
