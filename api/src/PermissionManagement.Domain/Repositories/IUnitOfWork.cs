namespace PermissionManagement.Domain.Repositories;

public interface IUnitOfWork : IDisposable
{
    IPermissionRepository Permissions { get; }
    IPermissionTypeRepository PermissionTypes { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
