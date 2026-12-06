using gestion_academica.Data;
using gestion_academica.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Services;

public class ConsultaService(AcademicaDbContext db) : IConsultaService
{
    public async Task<ConsultaViewModel> GetAsync(int? periodoId, int? asignaturaId, int? docenteId, int? aulaId)
    {
        var periodos = await db.PeriodosAcademicos.AsNoTracking().OrderByDescending(x => x.FechaInicio).ToListAsync();
        var asignaturas = await db.Asignaturas.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync();
        var docentes = await db.Docentes.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync();
        var aulas = await db.Aulas.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Codigo).ToListAsync();

        var query = db.AsignacionesAcademicas
            .AsNoTracking()
            .Include(x => x.Seccion).ThenInclude(x => x.Asignatura).ThenInclude(x => x.Carrera)
            .Include(x => x.Docente)
            .Include(x => x.Aula)
            .Include(x => x.Horario)
            .Where(x => x.Estado == "Asignada");

        if (periodoId is not null) query = query.Where(x => x.Seccion.IdPeriodo == periodoId);
        if (asignaturaId is not null) query = query.Where(x => x.Seccion.IdAsignatura == asignaturaId);
        if (docenteId is not null) query = query.Where(x => x.IdDocente == docenteId);
        if (aulaId is not null) query = query.Where(x => x.IdAula == aulaId);

        return new ConsultaViewModel
        {
            Periodos = periodos,
            Asignaturas = asignaturas,
            Docentes = docentes,
            Aulas = aulas,
            Asignaciones = await query.OrderBy(x => x.Seccion.Asignatura.Nombre)
                .ThenBy(x => x.Seccion.CodigoSeccion).ToListAsync(),
            PeriodoId = periodoId,
            AsignaturaId = asignaturaId,
            DocenteId = docenteId,
            AulaId = aulaId
        };
    }
}