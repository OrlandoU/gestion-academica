using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class AsignacionAcademicaConfiguration : IEntityTypeConfiguration<AsignacionAcademica>
{
    public void Configure(EntityTypeBuilder<AsignacionAcademica> builder)
    {
        builder.HasKey(x => x.IdAsignacion);

        builder.ToTable("AsignacionAcademica", table =>
            table.HasCheckConstraint("CK_Asignacion_Estado", "[Estado] IN ('Asignada', 'Cancelada')"));

        builder.Property(x => x.FechaAsignacion).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        builder.Property(x => x.Estado).HasMaxLength(30).IsUnicode(false).HasDefaultValue("Asignada");

        builder.HasIndex(x => x.IdSeccion)
            .IsUnique()
            .HasDatabaseName("UX_Asignacion_Seccion_Activa")
            .HasFilter("[Estado] = 'Asignada'");

        builder.HasOne(x => x.Seccion)
            .WithMany(x => x.AsignacionesAcademicas)
            .HasForeignKey(x => x.IdSeccion)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Docente)
            .WithMany(x => x.AsignacionesAcademicas)
            .HasForeignKey(x => x.IdDocente)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Aula)
            .WithMany(x => x.AsignacionesAcademicas)
            .HasForeignKey(x => x.IdAula)
            .OnDelete(DeleteBehavior.NoAction);
    }
}