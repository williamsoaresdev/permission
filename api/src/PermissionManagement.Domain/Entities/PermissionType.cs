namespace PermissionManagement.Domain.Entities;

public class PermissionType
{
    public int Id { get; private set; }
    public string Descripcion { get; private set; }

    private PermissionType() { }

    public PermissionType(string descripcion)
    {
        ValidateDescripcion(descripcion);
        Descripcion = descripcion;
    }

    public void Update(string descripcion)
    {
        ValidateDescripcion(descripcion);
        Descripcion = descripcion;
    }

    private void ValidateDescripcion(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("Descripcion cannot be empty", nameof(descripcion));
    }
}
