using PermissionManagement.Domain.Entities;

namespace PermissionManagement.Domain.Repositories;

public interface IPermissionTypeRepository
{
    Task<PermissionType?> GetByIdAsync(int id);
    Task<IEnumerable<PermissionType>> GetAllAsync();
    Task AddAsync(PermissionType permissionType);
    Task UpdateAsync(PermissionType permissionType);
    Task DeleteAsync(PermissionType permissionType);
}
