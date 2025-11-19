using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PermissionManagement.Application.Interfaces;
using PermissionManagement.Domain.Repositories;
using PermissionManagement.Infrastructure.Persistence;
using PermissionManagement.Infrastructure.Repositories;
using PermissionManagement.Infrastructure.Services;

namespace PermissionManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IPermissionTypeRepository, PermissionTypeRepository>();

        // Changed from Singleton to Scoped for proper lifecycle management
        services.AddScoped<IElasticsearchService, ElasticsearchService>();
        services.AddScoped<IKafkaProducer, KafkaProducer>();

        return services;
    }
}
