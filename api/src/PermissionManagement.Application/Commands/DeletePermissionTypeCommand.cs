using MediatR;

namespace PermissionManagement.Application.Commands;

public record DeletePermissionTypeCommand(int Id) : IRequest<Unit>;
