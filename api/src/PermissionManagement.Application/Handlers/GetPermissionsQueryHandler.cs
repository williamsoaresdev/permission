using MediatR;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Application.Queries;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, IEnumerable<PermissionDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IElasticsearchService _elasticsearchService;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<GetPermissionsQueryHandler> _logger;

    public GetPermissionsQueryHandler(
        IUnitOfWork unitOfWork,
        IElasticsearchService elasticsearchService,
        IKafkaProducer kafkaProducer,
        ILogger<GetPermissionsQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _elasticsearchService = elasticsearchService;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<IEnumerable<PermissionDto>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving all permissions");
        
        var permissions = await _unitOfWork.Permissions.GetAllAsync();

        var permissionDtos = permissions.Select(p => new PermissionDto
        {
            Id = p.Id,
            NombreEmpleado = p.NombreEmpleado,
            ApellidoEmpleado = p.ApellidoEmpleado,
            TipoPermiso = p.TipoPermiso,
            TipoPermisoDescripcion = p.PermissionType?.Descripcion,
            FechaPermiso = p.FechaPermiso
        }).ToList();

        _logger.LogInformation("Retrieved {Count} permissions", permissionDtos.Count);

        try
        {
            foreach (var permissionDto in permissionDtos)
            {
                await _elasticsearchService.IndexPermissionAsync(permissionDto);
            }

            await _kafkaProducer.ProduceAsync(new KafkaOperationDto
            {
                Id = Guid.NewGuid(),
                NombreOperacion = "get"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish to external systems when retrieving permissions");
            // Continue despite external system failures
        }

        return permissionDtos;
    }
}
