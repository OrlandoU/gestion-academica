using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class AsignacionesViewModel
{
    public IList<PeriodoAcademico> Periodos { get; set; } = [];
    public IList<Seccion> Secciones { get; set; } = [];
    public IList<Docente> Docentes { get; set; } = [];
    public IList<Aula> Aulas { get; set; } = [];
    public IList<AsignacionAcademica> Asignaciones { get; set; } = [];
    public int? PeriodoId { get; set; }
    public AsignacionForm Form { get; set; } = new();
}

public class AsignacionForm
{
    public int IdAsignacion { get; set; }
    public int IdSeccion { get; set; }
    public int IdDocente { get; set; }
    public int IdAula { get; set; }
    public TimeOnly HoraInicio { get; set; } = new(8, 0);
    public TimeOnly HoraFin { get; set; } = new(10, 0);
    public bool Lunes { get; set; }
    public bool Martes { get; set; }
    public bool Miercoles { get; set; }
    public bool Jueves { get; set; }
    public bool Viernes { get; set; }
    public bool Sabado { get; set; }

    public bool TieneDia => Lunes || Martes || Miercoles || Jueves || Viernes || Sabado;
}