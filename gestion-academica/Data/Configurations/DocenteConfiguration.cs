using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class DocenteConfiguration : IEntityTypeConfiguration<Docente>
{
    public void Configure(EntityTypeBuilder<Docente> builder)
    {
        builder.ToTable("Docente");
        builder.HasKey(x => x.IdDocente);

        builder.Property(x => x.Nombre).HasMaxLength(150).IsUnicode(false);
        builder.Property(x => x.Correo).HasMaxLength(150).IsUnicode(false);
        builder.Property(x => x.Telefono).HasMaxLength(20).IsUnicode(false);
        builder.Property(x => x.Estado).HasDefaultValue(true);
    }
}