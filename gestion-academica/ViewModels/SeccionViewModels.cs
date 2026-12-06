using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class SeccionesViewModel
{
    public IList<PeriodoAcademico> Periodos { get; set; } = [];
    public IList<Carrera> Carreras { get; set; } = [];
    public IList<Asignatura> Asignaturas { get; set; } = [];
    public IList<Seccion> Secciones { get; set; } = [];
    public int? PeriodoId { get; set; }
    public int? CarreraId { get; set; }
    public SeccionForm Form { get; set; } = new();
}

public class SeccionForm
{
    public int IdSeccion { get; set; }
    public int IdAsignatura { get; set; }
    public int Cupo { get; set; } = 1;
}