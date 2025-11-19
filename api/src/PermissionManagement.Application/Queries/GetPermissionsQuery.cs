using MediatR;
using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Queries;

public record GetPermissionsQuery : IRequest<IEnumerable<PermissionDto>>;
