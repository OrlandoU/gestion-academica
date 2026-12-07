using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class PeriodosViewModel
{
    public IList<PeriodoAcademico> Periodos { get; set; } = [];
    public PeriodoForm Form { get; set; } = new();
    public PeriodoDashboardViewModel? Dashboard { get; set; }
}

public class PeriodoDashboardViewModel
{
    public int IdPeriodo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public int TotalSecciones { get; set; }
    public int SeccionesPendientes { get; set; }
    public int AsignacionesRealizadas { get; set; }
    public int AulasUtilizadas { get; set; }
    public int TotalAulas { get; set; }
    public IList<AulaUsoViewModel> UsoAulas { get; set; } = [];
}

public class AulaUsoViewModel
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Tipo { get; set; }
    public int Capacidad { get; set; }
    public int Asignaciones { get; set; }
}

public class PeriodoForm
{
    public int IdPeriodo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(4));
}