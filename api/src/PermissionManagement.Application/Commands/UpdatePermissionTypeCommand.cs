using MediatR;

namespace PermissionManagement.Application.Commands;

public record UpdatePermissionTypeCommand(int Id, string Descripcion) : IRequest<Unit>;
