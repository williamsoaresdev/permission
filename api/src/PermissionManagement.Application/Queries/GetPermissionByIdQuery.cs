using MediatR;
using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Queries;

public record GetPermissionByIdQuery(int Id) : IRequest<PermissionDto?>;
