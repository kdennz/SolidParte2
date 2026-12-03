namespace ColegioApp.Dominio.Entidades;

public class Profesor : Persona
{
    public Profesor(string nombres, string apellidos, string cedula, string email, string telefono, DateTime fechaNacimiento, string especialidad)
        : base(nombres, apellidos, cedula, email, telefono, fechaNacimiento)
    {
        Especialidad = Requerido(especialidad, "Especialidad");
    }

    public string Especialidad { get; }

    public override string Rol => "Profesor";
    public override string Detalle => Especialidad;
}
