using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Registro;

public sealed class RegistradorProfesor : IRegistradorPersona
{
    private readonly IWriteRepository<Profesor> _repo;
    public RegistradorProfesor(IWriteRepository<Profesor> repo) { _repo = repo; }

    public string Tipo => "Profesor";
    public string EtiquetaExtra => "Especialidad:";

    public void Registrar(DatosPersona d) =>
        _repo.Agregar(new Profesor(d.Nombres, d.Apellidos, d.Cedula, d.Email, d.Telefono, d.FechaNacimiento, d.Extra));
}

public sealed class RegistradorEstudiante : IRegistradorPersona
{
    private readonly IWriteRepository<Estudiante> _repo;
    public RegistradorEstudiante(IWriteRepository<Estudiante> repo) { _repo = repo; }

    public string Tipo => "Estudiante";
    public string EtiquetaExtra => "Matrícula:";

    public void Registrar(DatosPersona d) =>
        _repo.Agregar(new Estudiante(d.Nombres, d.Apellidos, d.Cedula, d.Email, d.Telefono, d.FechaNacimiento, d.Extra));
}

public sealed class RegistradorAdministrativo : IRegistradorPersona
{
    private readonly IWriteRepository<Administrativo> _repo;
    public RegistradorAdministrativo(IWriteRepository<Administrativo> repo) { _repo = repo; }

    public string Tipo => "Administrativo";
    public string EtiquetaExtra => "Cargo:";

    public void Registrar(DatosPersona d) =>
        _repo.Agregar(new Administrativo(d.Nombres, d.Apellidos, d.Cedula, d.Email, d.Telefono, d.FechaNacimiento, d.Extra));
}

public sealed class RegistradorPadre : IRegistradorPersona
{
    private readonly IWriteRepository<Padre> _repo;
    public RegistradorPadre(IWriteRepository<Padre> repo) { _repo = repo; }

    public string Tipo => "Padre/Tutor";
    public string EtiquetaExtra => "Ocupación:";

    public void Registrar(DatosPersona d) =>
        _repo.Agregar(new Padre(d.Nombres, d.Apellidos, d.Cedula, d.Email, d.Telefono, d.FechaNacimiento, d.Extra));
}
