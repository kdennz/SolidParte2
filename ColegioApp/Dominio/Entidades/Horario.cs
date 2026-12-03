namespace ColegioApp.Dominio.Entidades;

/// <summary>Bloque de clase: qué asignatura, quién la imparte, dónde y cuándo.</summary>
public class Horario : Entidad
{
    public Horario(Guid cursoId, Guid asignaturaId, Guid profesorId, Guid aulaId, DayOfWeek dia, TimeSpan inicio, TimeSpan fin)
    {
        if (fin <= inicio) throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.");
        CursoId = cursoId;
        AsignaturaId = asignaturaId;
        ProfesorId = profesorId;
        AulaId = aulaId;
        Dia = dia;
        Inicio = inicio;
        Fin = fin;
    }

    public Guid CursoId { get; }
    public Guid AsignaturaId { get; }
    public Guid ProfesorId { get; }
    public Guid AulaId { get; }
    public DayOfWeek Dia { get; }
    public TimeSpan Inicio { get; }
    public TimeSpan Fin { get; }

    /// <summary>Indica si este bloque se cruza en el tiempo con otro.</summary>
    public bool Solapa(Horario otro) => Dia == otro.Dia && Inicio < otro.Fin && otro.Inicio < Fin;
}
