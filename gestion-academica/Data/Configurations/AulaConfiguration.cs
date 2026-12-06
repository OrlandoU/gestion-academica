using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class AulaConfiguration : IEntityTypeConfiguration<Aula>
{
    public void Configure(EntityTypeBuilder<Aula> builder)
    {
        builder.HasKey(x => x.IdAula);

        builder.ToTable("Aula", table =>
            table.HasCheckConstraint("CK_Aula_Capacidad", "[Capacidad] > 0"));

        builder.Property(x => x.Codigo).HasMaxLength(20).IsUnicode(false);
        builder.Property(x => x.Nombre).HasMaxLength(100).IsUnicode(false);
        builder.Property(x => x.Tipo).HasMaxLength(50).IsUnicode(false);
        builder.Property(x => x.Estado).HasDefaultValue(true);
        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}