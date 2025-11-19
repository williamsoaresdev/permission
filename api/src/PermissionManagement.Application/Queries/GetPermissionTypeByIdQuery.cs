using MediatR;
using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Queries;

public record GetPermissionTypeByIdQuery(int Id) : IRequest<PermissionTypeDto?>;
