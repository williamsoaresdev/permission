using MediatR;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Queries;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class GetPermissionTypesQueryHandler : IRequestHandler<GetPermissionTypesQuery, IEnumerable<PermissionTypeDto>>
{
    private readonly IPermissionTypeRepository _repository;

    public GetPermissionTypesQueryHandler(IPermissionTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PermissionTypeDto>> Handle(GetPermissionTypesQuery request, CancellationToken cancellationToken)
    {
        var permissionTypes = await _repository.GetAllAsync();
        return permissionTypes.Select(pt => new PermissionTypeDto(pt.Id, pt.Descripcion));
    }
}
