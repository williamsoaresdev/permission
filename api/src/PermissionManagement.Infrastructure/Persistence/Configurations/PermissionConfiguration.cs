using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PermissionManagement.Domain.Entities;

namespace PermissionManagement.Infrastructure.Persistence.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permisos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.NombreEmpleado)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.ApellidoEmpleado)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.TipoPermiso)
            .IsRequired();

        builder.Property(p => p.FechaPermiso)
            .IsRequired();

        builder.HasOne(p => p.PermissionType)
            .WithMany()
            .HasForeignKey(p => p.TipoPermiso)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
