namespace ColegioApp.Dominio.Entidades;

/// <summary>Padre, madre o tutor de uno o más estudiantes.</summary>
public class Padre : Persona
{
    private readonly List<Guid> _hijosIds = new List<Guid>();

    public Padre(string nombres, string apellidos, string cedula, string email, string telefono, DateTime fechaNacimiento, string ocupacion)
        : base(nombres, apellidos, cedula, email, telefono, fechaNacimiento)
    {
        Ocupacion = (ocupacion ?? string.Empty).Trim();
    }

    public string Ocupacion { get; }
    public IReadOnlyList<Guid> HijosIds => _hijosIds;

    public override string Rol => "Padre/Tutor";
    public override string Detalle => string.IsNullOrEmpty(Ocupacion) ? "-" : Ocupacion;

    public void VincularHijo(Guid estudianteId)
    {
        if (!_hijosIds.Contains(estudianteId)) _hijosIds.Add(estudianteId);
    }
}
