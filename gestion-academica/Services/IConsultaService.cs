using gestion_academica.ViewModels;

namespace gestion_academica.Services;

public interface IConsultaService
{
    Task<ConsultaViewModel> GetAsync(int? periodoId, int? asignaturaId, int? docenteId, int? aulaId);
}