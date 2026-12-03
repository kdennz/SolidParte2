using ColegioApp.Dominio;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Servicios;

public sealed class InscripcionService : IInscripcionService
{
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IReadRepository<Curso> _cursos;
    private readonly IRepository<Inscripcion> _inscripciones;
    private readonly IReadOnlyList<IReglaInscripcion> _reglas;

    public InscripcionService(
        IReadRepository<Estudiante> estudiantes,
        IReadRepository<Curso> cursos,
        IRepository<Inscripcion> inscripciones,
        IEnumerable<IReglaInscripcion> reglas)
    {
        _estudiantes = estudiantes;
        _cursos = cursos;
        _inscripciones = inscripciones;
        _reglas = reglas.ToList();
    }

    public Resultado Inscribir(Guid estudianteId, Guid cursoId)
    {
        Estudiante? estudiante = _estudiantes.ObtenerPorId(estudianteId);
        if (estudiante is null) return Resultado.Error("Seleccione un estudiante.");

        Curso? curso = _cursos.ObtenerPorId(cursoId);
        if (curso is null) return Resultado.Error("Seleccione un curso.");

        IReadOnlyList<Inscripcion> activas = _inscripciones.ObtenerTodos().Where(i => i.Activa).ToList();

        foreach (IReglaInscripcion regla in _reglas)
        {
            string? error = regla.Validar(estudiante, curso, activas);
            if (error is not null) return Resultado.Error(error);
        }

        _inscripciones.Agregar(new Inscripcion(estudiante.Id, curso.Id, DateTime.Today));
        return Resultado.Ok($"{estudiante.NombreCompleto} fue inscrito(a) en {curso.Nombre}.");
    }

    public IReadOnlyList<Inscripcion> ObtenerPorCurso(Guid cursoId) =>
        _inscripciones.ObtenerTodos().Where(i => i.Activa && i.CursoId == cursoId).ToList();
}
