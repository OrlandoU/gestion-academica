using gestion_academica.Models;

namespace gestion_academica.ViewModels;

public class ConsultaViewModel
{
    public IList<PeriodoAcademico> Periodos { get; set; } = [];
    public IList<Asignatura> Asignaturas { get; set; } = [];
    public IList<Docente> Docentes { get; set; } = [];
    public IList<Aula> Aulas { get; set; } = [];
    public IList<AsignacionAcademica> Asignaciones { get; set; } = [];
    public int? PeriodoId { get; set; }
    public int? AsignaturaId { get; set; }
    public int? DocenteId { get; set; }
    public int? AulaId { get; set; }
}