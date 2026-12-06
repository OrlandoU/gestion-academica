using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class AsignaturaConfiguration : IEntityTypeConfiguration<Asignatura>
{
    public void Configure(EntityTypeBuilder<Asignatura> builder)
    {
        builder.HasKey(x => x.IdAsignatura);

        builder.ToTable("Asignatura", table =>
            table.HasCheckConstraint("CK_Asignatura_Unidades", "[UnidadesValorativas] > 0"));

        builder.Property(x => x.Codigo).HasMaxLength(20).IsUnicode(false);
        builder.Property(x => x.Nombre).HasMaxLength(150).IsUnicode(false);
        builder.Property(x => x.Estado).HasDefaultValue(true);

        builder.HasIndex(x => new { x.IdCarrera, x.Codigo }).IsUnique()
            .HasDatabaseName("UQ_Asignatura_Carrera_Codigo");

        builder.HasOne(x => x.Carrera)
            .WithMany(x => x.Asignaturas)
            .HasForeignKey(x => x.IdCarrera)
            .OnDelete(DeleteBehavior.NoAction);
    }
}