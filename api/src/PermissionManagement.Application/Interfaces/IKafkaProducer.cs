using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Interfaces;

public interface IKafkaProducer
{
    Task ProduceAsync(KafkaOperationDto operation);
}
