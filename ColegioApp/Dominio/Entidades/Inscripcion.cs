namespace ColegioApp.Dominio.Entidades;

/// <summary>Relación entre un estudiante y un curso.</summary>
public class Inscripcion : Entidad
{
    public Inscripcion(Guid estudianteId, Guid cursoId, DateTime fecha)
    {
        EstudianteId = estudianteId;
        CursoId = cursoId;
        Fecha = fecha;
        Activa = true;
    }

    public Guid EstudianteId { get; }
    public Guid CursoId { get; }
    public DateTime Fecha { get; }
    public bool Activa { get; private set; }

    public void Anular() => Activa = false;
}
