using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class PeriodoAcademicoConfiguration : IEntityTypeConfiguration<PeriodoAcademico>
{
    public void Configure(EntityTypeBuilder<PeriodoAcademico> builder)
    {
        builder.HasKey(x => x.IdPeriodo);

        builder.ToTable("PeriodoAcademico", table =>
        {
            table.HasCheckConstraint("CK_Periodo_Fechas", "[FechaFin] > [FechaInicio]");
            table.HasCheckConstraint("CK_Periodo_Estado", "[Estado] IN ('Planificacion', 'Activo', 'Finalizado')");
        });

        builder.Property(x => x.Nombre).HasMaxLength(100).IsUnicode(false);
        builder.Property(x => x.FechaInicio).HasColumnType("date");
        builder.Property(x => x.FechaFin).HasColumnType("date");
        builder.Property(x => x.Estado).HasMaxLength(30).IsUnicode(false).HasDefaultValue("Planificacion");
    }
}