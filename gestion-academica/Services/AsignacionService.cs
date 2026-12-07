using gestion_academica.Data;
using gestion_academica.Models;
using gestion_academica.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Services;

public class AsignacionService(AcademicaDbContext db) : IAsignacionService
{
    public async Task<AsignacionesViewModel> GetAsync(int? periodoId, int? editarId = null)
    {
        var periodos = await db.PeriodosAcademicos
            .AsNoTracking()
            .OrderByDescending(x => x.FechaInicio)
            .ToListAsync();
        periodoId ??= periodos.FirstOrDefault()?.IdPeriodo;

        var secciones = periodoId is null
            ? []
            : await db.Secciones.AsNoTracking()
                .Include(x => x.Asignatura)
                    .ThenInclude(x => x.Carrera)
                .Where(x => x.IdPeriodo == periodoId &&
                    (editarId.HasValue
                        ? !x.AsignacionesAcademicas.Any(a => a.Estado == "Asignada" && a.IdAsignacion != editarId.Value)
                        : !x.AsignacionesAcademicas.Any(a => a.Estado == "Asignada")))
                .OrderBy(x => x.Asignatura.Nombre)
                .ThenBy(x => x.CodigoSeccion)
                .ToListAsync();
        var docentes = await db.Docentes.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync();
        var aulas = await db.Aulas.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Codigo).ToListAsync();
        var asignaciones = periodoId is null
            ? []
            : await db.AsignacionesAcademicas.AsNoTracking()
                .Include(x => x.Seccion).ThenInclude(x => x.Asignatura).ThenInclude(x => x.Carrera)
                .Include(x => x.Docente)
                .Include(x => x.Aula)
                .Include(x => x.Horario)
                .Where(x => x.Seccion.IdPeriodo == periodoId && x.Estado == "Asignada")
                .OrderBy(x => x.Seccion.Asignatura.Nombre)
                .ThenBy(x => x.Seccion.CodigoSeccion)
                .ToListAsync();

        var form = new AsignacionForm();
        var asignacion = editarId is null ? null : asignaciones.FirstOrDefault(x => x.IdAsignacion == editarId);
        if (asignacion is not null)
        {
            form.IdAsignacion = asignacion.IdAsignacion;
            form.IdSeccion = asignacion.IdSeccion;
            form.IdDocente = asignacion.IdDocente;
            form.IdAula = asignacion.IdAula;
            form.HoraInicio = asignacion.Horario?.HoraInicio ?? new TimeOnly(8, 0);
            form.HoraFin = asignacion.Horario?.HoraFin ?? new TimeOnly(10, 0);
            form.Lunes = asignacion.Horario?.Lunes ?? false;
            form.Martes = asignacion.Horario?.Martes ?? false;
            form.Miercoles = asignacion.Horario?.Miercoles ?? false;
            form.Jueves = asignacion.Horario?.Jueves ?? false;
            form.Viernes = asignacion.Horario?.Viernes ?? false;
            form.Sabado = asignacion.Horario?.Sabado ?? false;
        }

        return new AsignacionesViewModel
        {
            Periodos = periodos,
            Secciones = secciones,
            Docentes = docentes,
            Aulas = aulas,
            Asignaciones = asignaciones,
            PeriodoId = periodoId,
            Form = form
        };
    }

    public async Task<ServiceResult> SaveAsync(int periodoId, AsignacionForm form)
    {
        if (form.HoraFin <= form.HoraInicio)
            return ServiceResult.Fail("La hora final debe ser posterior a la hora inicial.");
        if (!form.TieneDia)
            return ServiceResult.Fail("Seleccione al menos un día.");

        var codigoSeccion = form.HoraInicio.ToString("HHmm");

        var seccion = await db.Secciones
            .Include(x => x.AsignacionesAcademicas)
            .FirstOrDefaultAsync(x => x.IdSeccion == form.IdSeccion && x.IdPeriodo == periodoId);
        if (seccion is null) return ServiceResult.Fail("La sección no pertenece al periodo seleccionado.");

        var aula = await db.Aulas
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdAula == form.IdAula && x.Estado);
        if (aula is null) return ServiceResult.Fail("El aula no existe o está inactiva.");
        if (seccion.Cupo > aula.Capacidad)
            return ServiceResult.Fail($"El cupo de la sección ({seccion.Cupo}) supera la capacidad del aula ({aula.Capacidad}). Seleccione un aula con capacidad suficiente.");

        var codigoDuplicado = await db.Secciones.AnyAsync(x =>
            x.IdSeccion != seccion.IdSeccion &&
            x.IdAsignatura == seccion.IdAsignatura &&
            x.IdPeriodo == periodoId &&
            x.CodigoSeccion == codigoSeccion);
        if (codigoDuplicado) return ServiceResult.Fail("Ya existe ese código para la asignatura y periodo.");

        if (form.IdAsignacion == 0 && seccion.AsignacionesAcademicas.Any(x => x.Estado == "Asignada"))
            return ServiceResult.Fail("La sección ya tiene una asignación activa.");

        if (await ExisteConflictoConAula(form))
            return ServiceResult.Fail("El aula ya está asignada en ese día y horario.");

        if (await ExisteConflictoConDocente(form))
            return ServiceResult.Fail("El docente ya está asignado en ese día y horario.");

        var asignacion = form.IdAsignacion == 0
            ? new AsignacionAcademica()
            : await db.AsignacionesAcademicas.Include(x => x.Seccion).FirstOrDefaultAsync(x => x.IdAsignacion == form.IdAsignacion);
        if (asignacion is null) return ServiceResult.Fail("La asignación no existe.");

        if (asignacion.Seccion is not null && asignacion.IdSeccion != seccion.IdSeccion)
            asignacion.Seccion.CodigoSeccion = null;

        seccion.CodigoSeccion = codigoSeccion;

        asignacion.IdSeccion = form.IdSeccion;
        asignacion.IdDocente = form.IdDocente;
        asignacion.IdAula = form.IdAula;
        asignacion.Estado = "Asignada";

        if (form.IdAsignacion == 0)
            db.AsignacionesAcademicas.Add(asignacion);

        await db.SaveChangesAsync();

        var horario = await db.Horarios.SingleOrDefaultAsync(x => x.IdAsignacion == asignacion.IdAsignacion)
            ?? new Horario { IdAsignacion = asignacion.IdAsignacion };
        horario.HoraInicio = form.HoraInicio;
        horario.HoraFin = form.HoraFin;
        horario.Lunes = form.Lunes;
        horario.Martes = form.Martes;
        horario.Miercoles = form.Miercoles;
        horario.Jueves = form.Jueves;
        horario.Viernes = form.Viernes;
        horario.Sabado = form.Sabado;

        if (horario.IdHorario == 0)
            db.Horarios.Add(horario);

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CancelAsync(int id)
    {
        var asignacion = await db.AsignacionesAcademicas
            .Include(x => x.Seccion)
            .FirstOrDefaultAsync(x => x.IdAsignacion == id);
        if (asignacion is null) return ServiceResult.Fail("La asignación no existe.");

        asignacion.Estado = "Cancelada";
        asignacion.Seccion.CodigoSeccion = null;
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private async Task<bool> ExisteConflictoConAula(AsignacionForm form)
    {
        var asignaciones = await db.AsignacionesAcademicas
            .Include(x => x.Horario)
            .Where(x => x.Estado == "Asignada"
                && x.IdAsignacion != form.IdAsignacion
                && x.IdAula == form.IdAula)
            .ToListAsync();

        return ExisteSolapamiento(form, asignaciones);
    }

    private async Task<bool> ExisteConflictoConDocente(AsignacionForm form)
    {
        var asignaciones = await db.AsignacionesAcademicas
            .Include(x => x.Horario)
            .Where(x => x.Estado == "Asignada"
                && x.IdAsignacion != form.IdAsignacion
                && x.IdDocente == form.IdDocente)
            .ToListAsync();

        return ExisteSolapamiento(form, asignaciones);
    }

    private static bool ExisteSolapamiento(AsignacionForm form, IEnumerable<AsignacionAcademica> asignaciones) =>
        asignaciones.Any(x => x.Horario is not null
            && HayDiaCompartido(form, x.Horario)
            && form.HoraInicio < x.Horario.HoraFin
            && form.HoraFin > x.Horario.HoraInicio);

    private static bool HayDiaCompartido(AsignacionForm form, Horario horario) =>
        (form.Lunes && horario.Lunes) ||
        (form.Martes && horario.Martes) ||
        (form.Miercoles && horario.Miercoles) ||
        (form.Jueves && horario.Jueves) ||
        (form.Viernes && horario.Viernes) ||
        (form.Sabado && horario.Sabado);
}