using MediatR;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Queries;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class GetPermissionTypeByIdQueryHandler : IRequestHandler<GetPermissionTypeByIdQuery, PermissionTypeDto?>
{
    private readonly IPermissionTypeRepository _repository;

    public GetPermissionTypeByIdQueryHandler(IPermissionTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<PermissionTypeDto?> Handle(GetPermissionTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var permissionType = await _repository.GetByIdAsync(request.Id);
        return permissionType == null ? null : new PermissionTypeDto(permissionType.Id, permissionType.Descripcion);
    }
}
