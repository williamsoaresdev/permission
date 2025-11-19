using PermissionManagement.Application.DTOs;

namespace PermissionManagement.Application.Interfaces;

public interface IElasticsearchService
{
    Task IndexPermissionAsync(PermissionDto permission);
}
