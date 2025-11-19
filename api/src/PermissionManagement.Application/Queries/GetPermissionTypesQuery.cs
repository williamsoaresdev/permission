using MediatR;
using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Queries;

public record GetPermissionTypesQuery : IRequest<IEnumerable<PermissionTypeDto>>;
