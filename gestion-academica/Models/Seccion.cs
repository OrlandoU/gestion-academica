namespace gestion_academica.Models;

public class Seccion
{
    public int IdSeccion { get; set; }
    public int IdAsignatura { get; set; }
    public int IdPeriodo { get; set; }
    public string? CodigoSeccion { get; set; }
    public int Cupo { get; set; }
    public string Estado { get; set; } = null!;

    public Asignatura Asignatura { get; set; } = null!;
    public PeriodoAcademico Periodo { get; set; } = null!;
    public ICollection<AsignacionAcademica> AsignacionesAcademicas { get; set; } = new List<AsignacionAcademica>();
}