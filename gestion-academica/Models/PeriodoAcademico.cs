namespace gestion_academica.Models;

public class PeriodoAcademico
{
    public int IdPeriodo { get; set; }
    public string Nombre { get; set; } = null!;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public string Estado { get; set; } = null!;

    public ICollection<Seccion> Secciones { get; set; } = new List<Seccion>();
}