namespace PermissionManagement.Application.DTOs;

public record KafkaOperationDto
{
    public Guid Id { get; init; }
    public string NombreOperacion { get; init; }
}
