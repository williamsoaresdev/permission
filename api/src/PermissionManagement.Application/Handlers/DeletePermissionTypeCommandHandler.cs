using MediatR;
using PermissionManagement.Application.Commands;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class DeletePermissionTypeCommandHandler : IRequestHandler<DeletePermissionTypeCommand, Unit>
{
    private readonly IPermissionTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePermissionTypeCommandHandler(IPermissionTypeRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeletePermissionTypeCommand request, CancellationToken cancellationToken)
    {
        var permissionType = await _repository.GetByIdAsync(request.Id);
        if (permissionType == null)
            throw new KeyNotFoundException($"Permission type with ID {request.Id} not found");

        await _repository.DeleteAsync(permissionType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
