using gestion_academica.Data;
using gestion_academica.Models;
using gestion_academica.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica.Services;

public class DocenteService(AcademicaDbContext db) : IDocenteService
{
    public async Task<DocentesViewModel> GetAsync(int? editarId = null)
    {
        var docentes = await db.Docentes
            .AsNoTracking()
            .OrderBy(x => x.Nombre)
            .ToListAsync();

        var form = new DocenteForm();
        var docente = editarId is null ? null : docentes.FirstOrDefault(x => x.IdDocente == editarId);
        if (docente is not null)
        {
            form.IdDocente = docente.IdDocente;
            form.Nombre = docente.Nombre;
            form.Correo = docente.Correo;
            form.Telefono = docente.Telefono;
            form.Estado = docente.Estado;
        }

        return new DocentesViewModel { Docentes = docentes, Form = form };
    }

    public async Task<ServiceResult> SaveAsync(DocenteForm form)
    {
        if (string.IsNullOrWhiteSpace(form.Nombre))
            return ServiceResult.Fail("El nombre del docente es obligatorio.");
        if (form.Nombre.Trim().Length > 150)
            return ServiceResult.Fail("El nombre no puede superar los 150 caracteres.");
        if (form.Correo?.Length > 150)
            return ServiceResult.Fail("El correo no puede superar los 150 caracteres.");
        if (form.Telefono?.Length > 20)
            return ServiceResult.Fail("El teléfono no puede superar los 20 caracteres.");

        var docente = form.IdDocente == 0
            ? new Docente()
            : await db.Docentes.FindAsync(form.IdDocente);

        if (docente is null) return ServiceResult.Fail("El docente no existe.");

        docente.Nombre = form.Nombre.Trim();
        docente.Correo = string.IsNullOrWhiteSpace(form.Correo) ? null : form.Correo.Trim();
        docente.Telefono = string.IsNullOrWhiteSpace(form.Telefono) ? null : form.Telefono.Trim();
        docente.Estado = form.Estado;

        if (form.IdDocente == 0)
            db.Docentes.Add(docente);

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var docente = await db.Docentes.FindAsync(id);
        if (docente is null) return ServiceResult.Fail("El docente no existe.");

        var tieneAsignaciones = await db.AsignacionesAcademicas
            .AnyAsync(x => x.IdDocente == id);
        if (tieneAsignaciones)
            return ServiceResult.Fail("No se puede eliminar el docente porque tiene asignaciones académicas asociadas.");

        db.Docentes.Remove(docente);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
