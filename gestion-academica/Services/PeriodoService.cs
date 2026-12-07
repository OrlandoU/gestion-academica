using gestion_academica.Data;
using gestion_academica.Models;
using gestion_academica.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Services;

public class PeriodoService(AcademicaDbContext db) : IPeriodoService
{
    public async Task<PeriodosViewModel> GetAsync(int? editarId = null)
    {
        var periodos = await db.PeriodosAcademicos
            .AsNoTracking()
            .OrderByDescending(x => x.FechaInicio)
            .ToListAsync();

        var form = new PeriodoForm();
        var periodo = editarId is null ? null : periodos.FirstOrDefault(x => x.IdPeriodo == editarId);
        if (periodo is not null)
        {
            form.IdPeriodo = periodo.IdPeriodo;
            form.Nombre = periodo.Nombre;
            form.FechaInicio = periodo.FechaInicio;
            form.FechaFin = periodo.FechaFin;
        }

        var periodoActivo = periodos
            .Where(x => x.Estado == "Activo")
            .OrderByDescending(x => x.FechaInicio)
            .ThenByDescending(x => x.IdPeriodo)
            .FirstOrDefault();
        var dashboard = periodoActivo is null ? null : await GetDashboardAsync(periodoActivo);

        return new PeriodosViewModel { Periodos = periodos, Form = form, Dashboard = dashboard };
    }

    public async Task<ServiceResult> SaveAsync(PeriodoForm form)
    {
        if (string.IsNullOrWhiteSpace(form.Nombre))
            return ServiceResult.Fail("El nombre del periodo es obligatorio.");
        if (form.FechaFin <= form.FechaInicio)
            return ServiceResult.Fail("La fecha final debe ser posterior a la fecha inicial.");

        var periodo = form.IdPeriodo == 0
            ? new PeriodoAcademico { Estado = "Planificacion" }
            : await db.PeriodosAcademicos.FindAsync(form.IdPeriodo);

        if (periodo is null) return ServiceResult.Fail("El periodo no existe.");

        periodo.Nombre = form.Nombre.Trim();
        periodo.FechaInicio = form.FechaInicio;
        periodo.FechaFin = form.FechaFin;

        if (form.IdPeriodo == 0)
            db.PeriodosAcademicos.Add(periodo);

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ChangeStateAsync(int id, string estado)
    {
        if (estado is not ("Planificacion" or "Activo" or "Finalizado"))
            return ServiceResult.Fail("Estado no válido.");

        var periodo = await db.PeriodosAcademicos.FindAsync(id);
        if (periodo is null) return ServiceResult.Fail("El periodo no existe.");

        periodo.Estado = estado;
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private async Task<PeriodoDashboardViewModel> GetDashboardAsync(PeriodoAcademico periodo)
    {
        var secciones = await db.Secciones
            .AsNoTracking()
            .Where(x => x.IdPeriodo == periodo.IdPeriodo)
            .Select(x => new
            {
                TieneAsignacion = x.AsignacionesAcademicas.Any(a => a.Estado == "Asignada")
            })
            .ToListAsync();

        var asignacionesPorAula = await db.AsignacionesAcademicas
            .AsNoTracking()
            .Where(x => x.Estado == "Asignada" && x.Seccion.IdPeriodo == periodo.IdPeriodo)
            .GroupBy(x => x.IdAula)
            .Select(x => new { IdAula = x.Key, Cantidad = x.Count() })
            .ToDictionaryAsync(x => x.IdAula, x => x.Cantidad);

        var aulas = await db.Aulas
            .AsNoTracking()
            .Where(x => x.Estado)
            .OrderBy(x => x.Codigo)
            .Select(x => new
            {
                x.IdAula,
                x.Codigo,
                x.Nombre,
                x.Tipo,
                x.Capacidad
            })
            .ToListAsync();
        var usoAulas = aulas
            .Select(x => new AulaUsoViewModel
            {
                Codigo = x.Codigo,
                Nombre = x.Nombre,
                Tipo = x.Tipo,
                Capacidad = x.Capacidad,
                Asignaciones = asignacionesPorAula.GetValueOrDefault(x.IdAula)
            })
            .OrderByDescending(x => x.Asignaciones)
            .ThenBy(x => x.Codigo)
            .ToList();

        return new PeriodoDashboardViewModel
        {
            IdPeriodo = periodo.IdPeriodo,
            Nombre = periodo.Nombre,
            FechaInicio = periodo.FechaInicio,
            FechaFin = periodo.FechaFin,
            TotalSecciones = secciones.Count,
            SeccionesPendientes = secciones.Count(x => !x.TieneAsignacion),
            AsignacionesRealizadas = asignacionesPorAula.Values.Sum(),
            AulasUtilizadas = usoAulas.Count(x => x.Asignaciones > 0),
            TotalAulas = usoAulas.Count,
            UsoAulas = usoAulas
        };
    }
}