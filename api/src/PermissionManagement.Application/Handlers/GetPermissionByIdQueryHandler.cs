using MediatR;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Queries;
using PermissionManagement.Domain.Repositories;

namespace PermissionManagement.Application.Handlers;

public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, PermissionDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetPermissionByIdQueryHandler> _logger;

    public GetPermissionByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetPermissionByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PermissionDto?> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Retrieving permission by Id: {Id}", request.Id);
        
        var permission = await _unitOfWork.Permissions.GetByIdAsync(request.Id);

        if (permission == null)
        {
            _logger.LogWarning("Permission not found - Id: {Id}", request.Id);
            return null;
        }

        _logger.LogInformation("Permission retrieved successfully - Id: {Id}", request.Id);
        
        return new PermissionDto
        {
            Id = permission.Id,
            NombreEmpleado = permission.NombreEmpleado,
            ApellidoEmpleado = permission.ApellidoEmpleado,
            TipoPermiso = permission.TipoPermiso,
            TipoPermisoDescripcion = permission.PermissionType?.Descripcion,
            FechaPermiso = permission.FechaPermiso
        };
    }
}
