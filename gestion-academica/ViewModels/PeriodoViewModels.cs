using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class PeriodosViewModel
{
    public IList<PeriodoAcademico> Periodos { get; set; } = [];
    public PeriodoForm Form { get; set; } = new();
}

public class PeriodoForm
{
    public int IdPeriodo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(4));
}