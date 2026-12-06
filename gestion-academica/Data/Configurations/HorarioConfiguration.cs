using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gestion_academica.Data.Configurations;

public class HorarioConfiguration : IEntityTypeConfiguration<Horario>
{
    public void Configure(EntityTypeBuilder<Horario> builder)
    {
        builder.HasKey(x => x.IdHorario);

        builder.ToTable("Horario", table =>
        {
            table.HasCheckConstraint("CK_Horario_Horas", "[HoraInicio] < [HoraFin]");
            table.HasCheckConstraint("CK_Horario_Dias", "CONVERT(INT, [Lunes]) + CONVERT(INT, [Martes]) + CONVERT(INT, [Miercoles]) + CONVERT(INT, [Jueves]) + CONVERT(INT, [Viernes]) + CONVERT(INT, [Sabado]) >= 1");
        });

        builder.Property(x => x.HoraInicio).HasColumnType("time");
        builder.Property(x => x.HoraFin).HasColumnType("time");
        builder.Property(x => x.Lunes).HasDefaultValue(false);
        builder.Property(x => x.Martes).HasDefaultValue(false);
        builder.Property(x => x.Miercoles).HasDefaultValue(false);
        builder.Property(x => x.Jueves).HasDefaultValue(false);
        builder.Property(x => x.Viernes).HasDefaultValue(false);
        builder.Property(x => x.Sabado).HasDefaultValue(false);

        builder.HasIndex(x => x.IdAsignacion).IsUnique()
            .HasDatabaseName("UQ_Horario_Asignacion");

        builder.HasOne(x => x.Asignacion)
            .WithOne(x => x.Horario)
            .HasForeignKey<Horario>(x => x.IdAsignacion)
            .OnDelete(DeleteBehavior.NoAction);
    }
}