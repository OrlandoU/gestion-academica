using gestion_academica.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Data;

public class AcademicaDbContext(DbContextOptions<AcademicaDbContext> options) : DbContext(options)
{
    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Aula> Aulas => Set<Aula>();
    public DbSet<Asignatura> Asignaturas => Set<Asignatura>();
    public DbSet<PeriodoAcademico> PeriodosAcademicos => Set<PeriodoAcademico>();
    public DbSet<Seccion> Secciones => Set<Seccion>();
    public DbSet<AsignacionAcademica> AsignacionesAcademicas => Set<AsignacionAcademica>();
    public DbSet<Horario> Horarios => Set<Horario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AcademicaDbContext).Assembly);
    }
}