using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class SeccionConfiguration : IEntityTypeConfiguration<Seccion>
{
    public void Configure(EntityTypeBuilder<Seccion> builder)
    {
        builder.HasKey(x => x.IdSeccion);

        builder.ToTable("Seccion", table =>
        {
            table.HasCheckConstraint("CK_Seccion_Cupo", "[Cupo] > 0");
            table.HasCheckConstraint("CK_Seccion_Estado", "[Estado] IN ('Abierta', 'Cerrada')");
        });

        builder.Property(x => x.CodigoSeccion).HasMaxLength(10).IsUnicode(false);
        builder.Property(x => x.Estado).HasMaxLength(30).IsUnicode(false).HasDefaultValue("Abierta");

        builder.HasIndex(x => new { x.IdAsignatura, x.IdPeriodo, x.CodigoSeccion }).IsUnique()
            .HasDatabaseName("UQ_Seccion_Asignatura_Periodo_Codigo")
            .HasFilter("[CodigoSeccion] IS NOT NULL");

        builder.HasOne(x => x.Asignatura)
            .WithMany(x => x.Secciones)
            .HasForeignKey(x => x.IdAsignatura)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Periodo)
            .WithMany(x => x.Secciones)
            .HasForeignKey(x => x.IdPeriodo)
            .OnDelete(DeleteBehavior.NoAction);
    }
}