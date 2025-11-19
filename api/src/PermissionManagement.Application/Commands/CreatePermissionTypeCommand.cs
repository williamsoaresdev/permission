using MediatR;

namespace PermissionManagement.Application.Commands;

public record CreatePermissionTypeCommand(string Descripcion) : IRequest<int>;
