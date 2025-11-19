namespace PermissionManagement.Application.DTOs;

public record PermissionDto
{
    public int Id { get; init; }
    public string NombreEmpleado { get; init; } = string.Empty;
    public string ApellidoEmpleado { get; init; } = string.Empty;
    public int TipoPermiso { get; init; }
    public string? TipoPermisoDescripcion { get; init; }
    public DateTime FechaPermiso { get; init; }
}
