namespace PermissionManagement.Domain.Entities;

public class Permission
{
    public int Id { get; private set; }
    public string NombreEmpleado { get; private set; }
    public string ApellidoEmpleado { get; private set; }
    public int TipoPermiso { get; private set; }
    public DateTime FechaPermiso { get; private set; }

    public virtual PermissionType PermissionType { get; private set; }

    private Permission() { }

    public Permission(string nombreEmpleado, string apellidoEmpleado, int tipoPermiso, DateTime fechaPermiso)
    {
        ValidateEmployeeData(nombreEmpleado, apellidoEmpleado);
        ValidatePermissionType(tipoPermiso);
        
        NombreEmpleado = nombreEmpleado;
        ApellidoEmpleado = apellidoEmpleado;
        TipoPermiso = tipoPermiso;
        FechaPermiso = fechaPermiso;
    }

    public void Modify(string nombreEmpleado, string apellidoEmpleado, int tipoPermiso, DateTime fechaPermiso)
    {
        ValidateEmployeeData(nombreEmpleado, apellidoEmpleado);
        ValidatePermissionType(tipoPermiso);
        
        NombreEmpleado = nombreEmpleado;
        ApellidoEmpleado = apellidoEmpleado;
        TipoPermiso = tipoPermiso;
        FechaPermiso = fechaPermiso;
    }

    private void ValidateEmployeeData(string nombreEmpleado, string apellidoEmpleado)
    {
        if (string.IsNullOrWhiteSpace(nombreEmpleado))
            throw new ArgumentException("NombreEmpleado cannot be empty", nameof(nombreEmpleado));
        
        if (string.IsNullOrWhiteSpace(apellidoEmpleado))
            throw new ArgumentException("ApellidoEmpleado cannot be empty", nameof(apellidoEmpleado));
    }

    private void ValidatePermissionType(int tipoPermiso)
    {
        if (tipoPermiso <= 0)
            throw new ArgumentException("TipoPermiso must be greater than zero", nameof(tipoPermiso));
    }
}
