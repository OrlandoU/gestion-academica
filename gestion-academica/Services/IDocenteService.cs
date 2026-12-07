using gestion_academica.ViewModels;

namespace gestion_academica.Services;

public interface IDocenteService
{
    Task<DocentesViewModel> GetAsync(int? editarId = null);
    Task<ServiceResult> SaveAsync(DocenteForm form);
    Task<ServiceResult> DeleteAsync(int id);
}
