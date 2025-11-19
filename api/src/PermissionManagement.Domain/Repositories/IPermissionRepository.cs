using PermissionManagement.Domain.Entities;

namespace PermissionManagement.Domain.Repositories;

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(int id);
    Task<IEnumerable<Permission>> GetAllAsync();
    Task<Permission> AddAsync(Permission permission);
    void Update(Permission permission);
    void Delete(Permission permission);
}
