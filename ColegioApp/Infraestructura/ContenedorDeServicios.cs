using ColegioApp.Aplicacion.Estrategias;
using ColegioApp.Aplicacion.Registro;
using ColegioApp.Aplicacion.Reglas;
using ColegioApp.Aplicacion.Servicios;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Infraestructura;

/// <summary>Raíz de composición: el único lugar que conoce las clases concretas y las conecta (DIP).
/// Para cambiar el cálculo de notas, agregar un descuento o una regla, solo se edita este archivo.</summary>
public sealed class ContenedorDeServicios
{
    public IRepository<Profesor> Profesores { get; } = new InMemoryRepository<Profesor>();
    public IRepository<Estudiante> Estudiantes { get; } = new InMemoryRepository<Estudiante>();
    public IRepository<Administrativo> Administrativos { get; } = new InMemoryRepository<Administrativo>();
    public IRepository<Padre> Padres { get; } = new InMemoryRepository<Padre>();
    public IRepository<Aula> Aulas { get; } = new InMemoryRepository<Aula>();
    public IRepository<Asignatura> Asignaturas { get; } = new InMemoryRepository<Asignatura>();
    public IRepository<Curso> Cursos { get; } = new InMemoryRepository<Curso>();

    public IReadOnlyList<IReadRepository<Persona>> PersonasLectura { get; }
    public IReadOnlyList<IRegistradorPersona> Registradores { get; }

    public IInscripcionService Inscripciones { get; }
    public IHorarioService Horarios { get; }
    public ICalificacionService Calificaciones { get; }
    public IPagoService Pagos { get; }
    public IFamiliaService Familia { get; }

    public ContenedorDeServicios()
    {
        PersonasLectura = new IReadRepository<Persona>[] { Profesores, Estudiantes, Administrativos, Padres };

        Registradores = new IRegistradorPersona[]
        {
            new RegistradorProfesor(Profesores),
            new RegistradorEstudiante(Estudiantes),
            new RegistradorAdministrativo(Administrativos),
            new RegistradorPadre(Padres)
        };

        Inscripciones = new InscripcionService(
            Estudiantes,
            Cursos,
            new InMemoryRepository<Inscripcion>(),
            new IReglaInscripcion[] { new CupoDisponibleRegla(), new NoDuplicadaRegla() });

        Horarios = new HorarioService(
            new InMemoryRepository<Horario>(),
            new IReglaConflictoHorario[] { new ConflictoDeAulaRegla(), new ConflictoDeProfesorRegla(), new ConflictoDeCursoRegla() });

        // Para usar promedio simple basta cambiar PromedioPonderado por PromedioSimple.
        Calificaciones = new CalificacionService(
            new InMemoryRepository<Calificacion>(),
            new PromedioPonderado(),
            new EscalaCalificacion());

        Pagos = new PagoService(
            new InMemoryRepository<Pago>(),
            Estudiantes,
            new IMetodoPago[] { new PagoEfectivo(), new PagoTarjeta(), new PagoTransferencia() },
            new IPoliticaDescuento[] { new DescuentoPagoAnticipado(), new DescuentoPorHermanos(Estudiantes) });

        Familia = new FamiliaService(Estudiantes, Padres);
    }
}
