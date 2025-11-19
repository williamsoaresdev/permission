using MediatR;

namespace PermissionManagement.Application.Commands;

public record RequestPermissionCommand : IRequest<int>
{
    public string NombreEmpleado { get; init; }
    public string ApellidoEmpleado { get; init; }
    public int TipoPermiso { get; init; }
    public DateTime FechaPermiso { get; init; }
}
