using gestion_academica.ViewModels;

namespace gestion_academica.Services;

public interface ISeccionService
{
    Task<SeccionesViewModel> GetAsync(int? periodoId, int? editarId = null);
    Task<ServiceResult> SaveAsync(int periodoId, SeccionForm form);
    Task<ServiceResult> DeleteAsync(int id);
}