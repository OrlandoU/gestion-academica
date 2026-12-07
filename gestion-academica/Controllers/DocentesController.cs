using gestion_academica.Services;
using gestion_academica.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace gestion_academica.Controllers;

public class DocentesController(IDocenteService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? editarId)
        => View(await service.GetAsync(editarId));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(DocenteForm form)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = await service.GetAsync();
            invalidModel.Form = form;
            return View("Index", invalidModel);
        }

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
    public async Task<IActionResult> Eliminar(int id)
    {
        var result = await service.DeleteAsync(id);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }
}
