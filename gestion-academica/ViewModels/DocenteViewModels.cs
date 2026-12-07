using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class DocentesViewModel
{
    public IList<Docente> Docentes { get; set; } = [];
    public DocenteForm Form { get; set; } = new();
}

public class DocenteForm
{
    public int IdDocente { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public bool Estado { get; set; } = true;
}
