using gestion_academica.ViewModels;

namespace gestion_academica.Services;

public interface IAsignacionService
{
    Task<AsignacionesViewModel> GetAsync(int? periodoId, int? editarId = null);
    Task<ServiceResult> SaveAsync(int periodoId, AsignacionForm form);
    Task<ServiceResult> CancelAsync(int id);
}