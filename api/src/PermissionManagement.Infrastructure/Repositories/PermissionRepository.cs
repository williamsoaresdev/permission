using Microsoft.EntityFrameworkCore;
using PermissionManagement.Domain.Entities;
using PermissionManagement.Domain.Repositories;
using PermissionManagement.Infrastructure.Persistence;

namespace PermissionManagement.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly ApplicationDbContext _context;

    public PermissionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Permission?> GetByIdAsync(int id)
    {
        return await _context.Permissions
            .Include(p => p.PermissionType)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Permission>> GetAllAsync()
    {
        return await _context.Permissions
            .Include(p => p.PermissionType)
            .ToListAsync();
    }

    public async Task<Permission> AddAsync(Permission permission)
    {
        await _context.Permissions.AddAsync(permission);
        return permission;
    }

    public void Update(Permission permission)
    {
        _context.Permissions.Update(permission);
    }

    public void Delete(Permission permission)
    {
        _context.Permissions.Remove(permission);
    }
}
