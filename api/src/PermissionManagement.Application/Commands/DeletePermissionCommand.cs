using MediatR;

namespace PermissionManagement.Application.Commands;

public record DeletePermissionCommand(int Id) : IRequest<Unit>;
