using gestion_academica.ViewModels;

namespace gestion_academica.Services;

public interface IPeriodoService
{
    Task<PeriodosViewModel> GetAsync(int? editarId = null);
    Task<ServiceResult> SaveAsync(PeriodoForm form);
    Task<ServiceResult> ChangeStateAsync(int id, string estado);
}