using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PermissionManagement.Domain.Entities;

namespace PermissionManagement.Infrastructure.Persistence.Configurations;

public class PermissionTypeConfiguration : IEntityTypeConfiguration<PermissionType>
{
    public void Configure(EntityTypeBuilder<PermissionType> builder)
    {
        builder.ToTable("TipoPermisos");

        builder.HasKey(pt => pt.Id);

        builder.Property(pt => pt.Id)
            .ValueGeneratedOnAdd();

        builder.Property(pt => pt.Descripcion)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasData(
            new { Id = 1, Descripcion = "Vacaciones" },
            new { Id = 2, Descripcion = "Licencia Médica" },
            new { Id = 3, Descripcion = "Permiso Personal" },
            new { Id = 4, Descripcion = "Día Libre" },
            new { Id = 5, Descripcion = "Permiso de Estudio" }
        );
    }
}
