namespace ColegioApp.Dominio.Entidades;

/// <summary>Grupo de estudiantes de un año escolar (por ejemplo "5to A").</summary>
public class Curso : Entidad
{
    private readonly List<Guid> _asignaturasIds = new List<Guid>();

    public Curso(string nombre, int anioEscolar, int capacidad)
    {
        Nombre = Requerido(nombre, "Nombre");
        if (anioEscolar < 2000) throw new ArgumentException("El año escolar no es válido.");
        if (capacidad <= 0) throw new ArgumentException("La capacidad debe ser mayor que cero.");
        AnioEscolar = anioEscolar;
        Capacidad = capacidad;
    }

    public string Nombre { get; }
    public int AnioEscolar { get; }
    public int Capacidad { get; }
    public Guid? ProfesorTitularId { get; private set; }
    public IReadOnlyList<Guid> AsignaturasIds => _asignaturasIds;

    public void AsignarTitular(Guid profesorId) => ProfesorTitularId = profesorId;

    public void AgregarAsignatura(Guid asignaturaId)
    {
        if (!_asignaturasIds.Contains(asignaturaId)) _asignaturasIds.Add(asignaturaId);
    }
}
