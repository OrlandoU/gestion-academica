namespace gestion_academica.Models;

public class Aula
{
    public int IdAula { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public int Capacidad { get; set; }
    public string? Tipo { get; set; }
    public bool Estado { get; set; }

    public ICollection<AsignacionAcademica> AsignacionesAcademicas { get; set; } = new List<AsignacionAcademica>();
}