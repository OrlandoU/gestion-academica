namespace gestion_academica.Models;

public class Carrera
{
    public int IdCarrera { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool Estado { get; set; }

    public ICollection<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
}