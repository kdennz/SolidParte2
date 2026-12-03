namespace ColegioApp.Dominio.Entidades;

public class Administrativo : Persona
{
    public Administrativo(string nombres, string apellidos, string cedula, string email, string telefono, DateTime fechaNacimiento, string cargo)
        : base(nombres, apellidos, cedula, email, telefono, fechaNacimiento)
    {
        Cargo = Requerido(cargo, "Cargo");
    }

    public string Cargo { get; }

    public override string Rol => "Administrativo";
    public override string Detalle => Cargo;
}
