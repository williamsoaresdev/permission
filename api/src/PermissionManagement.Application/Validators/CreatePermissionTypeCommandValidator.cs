using FluentValidation;
using PermissionManagement.Application.Commands;

namespace PermissionManagement.Application.Validators;

public class CreatePermissionTypeCommandValidator : AbstractValidator<CreatePermissionTypeCommand>
{
    public CreatePermissionTypeCommandValidator()
    {
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Descripcion is required")
            .MaximumLength(200).WithMessage("Descripcion cannot exceed 200 characters");
    }
}
