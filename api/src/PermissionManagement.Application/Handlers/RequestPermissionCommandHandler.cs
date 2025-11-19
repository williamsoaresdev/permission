using MediatR;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Domain.Entities;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class RequestPermissionCommandHandler : IRequestHandler<RequestPermissionCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IElasticsearchService _elasticsearchService;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<RequestPermissionCommandHandler> _logger;

    public RequestPermissionCommandHandler(
        IUnitOfWork unitOfWork,
        IElasticsearchService elasticsearchService,
        IKafkaProducer kafkaProducer,
        ILogger<RequestPermissionCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _elasticsearchService = elasticsearchService;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<int> Handle(RequestPermissionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Requesting new permission for employee: {Name} {LastName}",
            request.NombreEmpleado, request.ApellidoEmpleado);
        var permission = new Permission(
            request.NombreEmpleado,
            request.ApellidoEmpleado,
            request.TipoPermiso,
            request.FechaPermiso
        );

        var createdPermission = await _unitOfWork.Permissions.AddAsync(permission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Permission created successfully - Id: {Id}", createdPermission.Id);

        // Reload to get navigation properties
        var permissionWithType = await _unitOfWork.Permissions.GetByIdAsync(createdPermission.Id);
        
        var permissionDto = new PermissionDto
        {
            Id = createdPermission.Id,
            NombreEmpleado = createdPermission.NombreEmpleado,
            ApellidoEmpleado = createdPermission.ApellidoEmpleado,
            TipoPermiso = createdPermission.TipoPermiso,
            TipoPermisoDescripcion = permissionWithType?.PermissionType?.Descripcion,
            FechaPermiso = createdPermission.FechaPermiso
        };

        try
        {
            await _elasticsearchService.IndexPermissionAsync(permissionDto);
            await _kafkaProducer.ProduceAsync(new KafkaOperationDto
            {
                Id = Guid.NewGuid(),
                NombreOperacion = "request"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish to external systems after creating permission - Id: {Id}", createdPermission.Id);
            // Permission already saved, continue despite external system failures
        }

        return createdPermission.Id;
    }
}
