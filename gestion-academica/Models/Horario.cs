namespace gestion_academica.Models;

public class Horario
{
    public int IdHorario { get; set; }
    public int IdAsignacion { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public bool Lunes { get; set; }
    public bool Martes { get; set; }
    public bool Miercoles { get; set; }
    public bool Jueves { get; set; }
    public bool Viernes { get; set; }
    public bool Sabado { get; set; }

    public AsignacionAcademica Asignacion { get; set; } = null!;
}