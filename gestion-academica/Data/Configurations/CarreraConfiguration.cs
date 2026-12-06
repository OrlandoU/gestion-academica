using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class CarreraConfiguration : IEntityTypeConfiguration<Carrera>
{
    public void Configure(EntityTypeBuilder<Carrera> builder)
    {
        builder.ToTable("Carrera");
        builder.HasKey(x => x.IdCarrera);

        builder.Property(x => x.Nombre).HasMaxLength(150).IsUnicode(false);
        builder.Property(x => x.Descripcion).HasMaxLength(300).IsUnicode(false);
        builder.Property(x => x.Estado).HasDefaultValue(true);
    }
}