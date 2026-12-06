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

        return new PeriodosViewModel { Periodos = periodos, Form = form };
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
}