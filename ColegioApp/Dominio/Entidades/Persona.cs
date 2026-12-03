namespace ColegioApp.Dominio.Entidades;

/// <summary>
/// Abstracción común de las personas del colegio. Las subclases (Profesor, Estudiante,
/// Administrativo, Padre) pueden usarse en cualquier lugar donde se espere una Persona (LSP).
/// </summary>
public abstract class Persona : Entidad
{
    protected Persona(string nombres, string apellidos, string cedula, string email, string telefono, DateTime fechaNacimiento)
    {
        Nombres = Requerido(nombres, "Nombres");
        Apellidos = Requerido(apellidos, "Apellidos");
        Cedula = (cedula ?? string.Empty).Trim();
        Email = (email ?? string.Empty).Trim();
        Telefono = (telefono ?? string.Empty).Trim();
        FechaNacimiento = fechaNacimiento;
    }

    public string Nombres { get; }
    public string Apellidos { get; }
    public string Cedula { get; }
    public string Email { get; }
    public string Telefono { get; }
    public DateTime FechaNacimiento { get; }

    public string NombreCompleto => $"{Nombres} {Apellidos}";

    /// <summary>Nombre del rol (Profesor, Estudiante, ...).</summary>
    public abstract string Rol { get; }

    /// <summary>Dato descriptivo propio del rol (especialidad, matrícula, cargo...).</summary>
    public abstract string Detalle { get; }

    public int Edad(DateTime hoy)
    {
        int edad = hoy.Year - FechaNacimiento.Year;
        if (FechaNacimiento.Date > hoy.Date.AddYears(-edad)) edad--;
        return edad;
    }
}
