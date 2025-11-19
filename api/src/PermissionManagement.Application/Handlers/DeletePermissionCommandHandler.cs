using MediatR;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, Unit>
{
    private readonly IPermissionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IKafkaProducer _kafkaProducer;

    public DeletePermissionCommandHandler(
        IPermissionRepository repository, 
        IUnitOfWork unitOfWork,
        IKafkaProducer kafkaProducer)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _kafkaProducer = kafkaProducer;
    }

    public async Task<Unit> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _repository.GetByIdAsync(request.Id);
        if (permission == null)
            throw new KeyNotFoundException($"Permission with ID {request.Id} not found");

        _repository.Delete(permission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        await _kafkaProducer.ProduceAsync(new Application.DTOs.KafkaOperationDto
        {
            Id = Guid.NewGuid(),
            NombreOperacion = "delete"
        });

        return Unit.Value;
    }
}
