using gestion_academica.Services;
using gestion_academica.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace gestion_academica.Controllers;

public class PeriodosController(IPeriodoService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? editarId)
        => View(await service.GetAsync(editarId));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(PeriodoForm form)
    {
        var result = await service.SaveAsync(form);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            var model = await service.GetAsync();
            model.Form = form;
            return View("Index", model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Estado(int id, string estado)
    {
        var result = await service.ChangeStateAsync(id, estado);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }
}