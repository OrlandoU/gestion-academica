namespace gestion_academica.Models;

public class Docente
{
    public int IdDocente { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public bool Estado { get; set; }

    public ICollection<AsignacionAcademica> AsignacionesAcademicas { get; set; } = new List<AsignacionAcademica>();
}