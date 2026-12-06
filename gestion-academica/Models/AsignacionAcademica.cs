namespace gestion_academica.Models;

public class AsignacionAcademica
{
    public int IdAsignacion { get; set; }
    public int IdSeccion { get; set; }
    public int IdDocente { get; set; }
    public int IdAula { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public string Estado { get; set; } = null!;

    public Seccion Seccion { get; set; } = null!;
    public Docente Docente { get; set; } = null!;
    public Aula Aula { get; set; } = null!;
    public Horario? Horario { get; set; }
}