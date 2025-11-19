using MediatR;
using PermissionManagement.Application.Commands;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class UpdatePermissionTypeCommandHandler : IRequestHandler<UpdatePermissionTypeCommand, Unit>
{
    private readonly IPermissionTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePermissionTypeCommandHandler(IPermissionTypeRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdatePermissionTypeCommand request, CancellationToken cancellationToken)
    {
        var permissionType = await _repository.GetByIdAsync(request.Id);
        if (permissionType == null)
            throw new KeyNotFoundException($"Permission type with ID {request.Id} not found");

        permissionType.Update(request.Descripcion);
        await _repository.UpdateAsync(permissionType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
