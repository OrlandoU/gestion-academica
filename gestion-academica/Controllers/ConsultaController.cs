using gestion_academica.Services;
using Microsoft.AspNetCore.Mvc;

namespace gestion_academica.Controllers;

public class ConsultaController(IConsultaService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? periodoId, int? asignaturaId, int? docenteId, int? aulaId)
        => View(await service.GetAsync(periodoId, asignaturaId, docenteId, aulaId));
}