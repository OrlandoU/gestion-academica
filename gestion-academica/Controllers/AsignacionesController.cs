using gestion_academica.Services;
using gestion_academica.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace gestion_academica.Controllers;

public class AsignacionesController(IAsignacionService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? periodoId, int? editarId)
        => View(await service.GetAsync(periodoId, editarId));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(int periodoId, AsignacionForm form)
    {
        var result = await service.SaveAsync(periodoId, form);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            var model = await service.GetAsync(periodoId, form.IdAsignacion == 0 ? null : form.IdAsignacion);
            model.Form = form;
            return View("Index", model);
        }

        return RedirectToAction(nameof(Index), new { periodoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id, int periodoId)
    {
        var result = await service.CancelAsync(id);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index), new { periodoId });
    }
}