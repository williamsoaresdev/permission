using MediatR;

namespace PermissionManagement.Application.Commands;

public record ModifyPermissionCommand : IRequest<bool>
{
    public int Id { get; init; }
    public string NombreEmpleado { get; init; }
    public string ApellidoEmpleado { get; init; }
    public int TipoPermiso { get; init; }
    public DateTime FechaPermiso { get; init; }
}
