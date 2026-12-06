namespace gestion_academica.Models;

public class Asignatura
{
    public int IdAsignatura { get; set; }
    public int IdCarrera { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public int UnidadesValorativas { get; set; }
    public bool Estado { get; set; }

    public Carrera Carrera { get; set; } = null!;
    public ICollection<Seccion> Secciones { get; set; } = new List<Seccion>();
}