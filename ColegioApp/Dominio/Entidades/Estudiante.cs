namespace ColegioApp.Dominio.Entidades;

public class Estudiante : Persona
{
    private readonly List<Guid> _padresIds = new List<Guid>();

    public Estudiante(string nombres, string apellidos, string cedula, string email, string telefono, DateTime fechaNacimiento, string matricula)
        : base(nombres, apellidos, cedula, email, telefono, fechaNacimiento)
    {
        Matricula = Requerido(matricula, "Matrícula");
    }

    public string Matricula { get; }
    public IReadOnlyList<Guid> PadresIds => _padresIds;

    public override string Rol => "Estudiante";
    public override string Detalle => $"Matrícula {Matricula}";

    public void VincularPadre(Guid padreId)
    {
        if (!_padresIds.Contains(padreId)) _padresIds.Add(padreId);
    }
}
