using gestion_academica.Data;
using gestion_academica.Models;
using gestion_academica.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Services;

public class SeccionService(AcademicaDbContext db) : ISeccionService
{
    public async Task<SeccionesViewModel> GetAsync(int? periodoId, int? editarId = null)
    {
        var periodos = await db.PeriodosAcademicos
            .AsNoTracking()
            .OrderByDescending(x => x.FechaInicio)
            .ToListAsync();
        periodoId ??= periodos.FirstOrDefault()?.IdPeriodo;

        var carreras = await db.Carreras
            .AsNoTracking()
            .Where(x => x.Estado)
            .OrderBy(x => x.Nombre)
            .ToListAsync();

        var asignaturas = await db.Asignaturas
            .AsNoTracking()
            .Include(x => x.Carrera)
            .Where(x => x.Estado)
            .OrderBy(x => x.Nombre)
            .ToListAsync();
        var secciones = periodoId is null
            ? []
            : await db.Secciones
                .AsNoTracking()
                .Include(x => x.Asignatura)
                    .ThenInclude(x => x.Carrera)
                .Where(x => x.IdPeriodo == periodoId)
                .OrderBy(x => x.Asignatura.Nombre)
                .ThenBy(x => x.CodigoSeccion)
                .ToListAsync();

        var form = new SeccionForm();
        var seccion = editarId is null ? null : secciones.FirstOrDefault(x => x.IdSeccion == editarId);
        if (seccion is not null)
        {
            form.IdSeccion = seccion.IdSeccion;
            form.IdAsignatura = seccion.IdAsignatura;
            form.Cupo = seccion.Cupo;
        }

        return new SeccionesViewModel
        {
            Periodos = periodos,
            Carreras = carreras,
            Asignaturas = asignaturas,
            Secciones = secciones,
            PeriodoId = periodoId,
            CarreraId = seccion?.IdAsignatura is null ? null : asignaturas.First(x => x.IdAsignatura == seccion.IdAsignatura).IdCarrera,
            Form = form
        };
    }

    public async Task<ServiceResult> SaveAsync(int periodoId, SeccionForm form)
    {
        if (form.Cupo <= 0) return ServiceResult.Fail("El cupo debe ser mayor que cero.");

        var asignaturaExiste = await db.Asignaturas.AnyAsync(x => x.IdAsignatura == form.IdAsignatura && x.Estado);
        if (!asignaturaExiste) return ServiceResult.Fail("La asignatura no existe o está inactiva.");

        var seccion = form.IdSeccion == 0
            ? new Seccion { IdPeriodo = periodoId, Estado = "Abierta" }
            : await db.Secciones.FindAsync(form.IdSeccion);
        if (seccion is null) return ServiceResult.Fail("La sección no existe.");

        seccion.IdPeriodo = periodoId;
        seccion.IdAsignatura = form.IdAsignatura;
        seccion.Cupo = form.Cupo;

        if (form.IdSeccion == 0)
            db.Secciones.Add(seccion);

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var seccion = await db.Secciones.FindAsync(id);
        if (seccion is null) return ServiceResult.Fail("La sección no existe.");
        if (await db.AsignacionesAcademicas.AnyAsync(x => x.IdSeccion == id))
            return ServiceResult.Fail("No se puede eliminar una sección que tiene asignaciones.");

        db.Secciones.Remove(seccion);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}