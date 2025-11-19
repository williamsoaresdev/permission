using MediatR;
using PermissionManagement.Application.Commands;
using PermissionManagement.Domain.Entities;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class CreatePermissionTypeCommandHandler : IRequestHandler<CreatePermissionTypeCommand, int>
{
    private readonly IPermissionTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePermissionTypeCommandHandler(IPermissionTypeRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreatePermissionTypeCommand request, CancellationToken cancellationToken)
    {
        var permissionType = new PermissionType(request.Descripcion);
        await _repository.AddAsync(permissionType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return permissionType.Id;
    }
}
