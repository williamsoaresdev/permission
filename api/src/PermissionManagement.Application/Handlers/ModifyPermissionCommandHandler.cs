using MediatR;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class ModifyPermissionCommandHandler : IRequestHandler<ModifyPermissionCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IElasticsearchService _elasticsearchService;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<ModifyPermissionCommandHandler> _logger;

    public ModifyPermissionCommandHandler(
        IUnitOfWork unitOfWork,
        IElasticsearchService elasticsearchService,
        IKafkaProducer kafkaProducer,
        ILogger<ModifyPermissionCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _elasticsearchService = elasticsearchService;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<bool> Handle(ModifyPermissionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Modifying permission - Id: {Id}", request.Id);
        
        var permission = await _unitOfWork.Permissions.GetByIdAsync(request.Id);
        
        if (permission == null)
        {
            _logger.LogWarning("Permission not found for modification - Id: {Id}", request.Id);
            return false;
        }

        permission.Modify(
            request.NombreEmpleado,
            request.ApellidoEmpleado,
            request.TipoPermiso,
            request.FechaPermiso
        );

        _unitOfWork.Permissions.Update(permission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Permission modified successfully - Id: {Id}", permission.Id);

        var permissionDto = new PermissionDto
        {
            Id = permission.Id,
            NombreEmpleado = permission.NombreEmpleado,
            ApellidoEmpleado = permission.ApellidoEmpleado,
            TipoPermiso = permission.TipoPermiso,
            TipoPermisoDescripcion = permission.PermissionType?.Descripcion,
            FechaPermiso = permission.FechaPermiso
        };

        try
        {
            await _elasticsearchService.IndexPermissionAsync(permissionDto);
            await _kafkaProducer.ProduceAsync(new KafkaOperationDto
            {
                Id = Guid.NewGuid(),
                NombreOperacion = "modify"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish to external systems after modifying permission - Id: {Id}", permission.Id);
            // Permission already updated, continue despite external system failures
        }

        return true;
    }
}
