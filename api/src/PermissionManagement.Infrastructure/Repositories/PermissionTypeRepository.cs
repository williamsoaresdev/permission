using Microsoft.EntityFrameworkCore;
using PermissionManagement.Domain.Entities;
using PermissionManagement.Domain.Repositories;
using PermissionManagement.Infrastructure.Persistence;

namespace PermissionManagement.Infrastructure.Repositories;

public class PermissionTypeRepository : IPermissionTypeRepository
{
    private readonly ApplicationDbContext _context;

    public PermissionTypeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PermissionType?> GetByIdAsync(int id)
    {
        return await _context.PermissionTypes.FindAsync(id);
    }

    public async Task<IEnumerable<PermissionType>> GetAllAsync()
    {
        return await _context.PermissionTypes.ToListAsync();
    }

    public async Task AddAsync(PermissionType permissionType)
    {
        await _context.PermissionTypes.AddAsync(permissionType);
    }

    public async Task UpdateAsync(PermissionType permissionType)
    {
        _context.PermissionTypes.Update(permissionType);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(PermissionType permissionType)
    {
        _context.PermissionTypes.Remove(permissionType);
        await Task.CompletedTask;
    }
}
