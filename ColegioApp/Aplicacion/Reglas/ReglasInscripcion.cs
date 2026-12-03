using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Reglas;

public sealed class CupoDisponibleRegla : IReglaInscripcion
{
    public string? Validar(Estudiante estudiante, Curso curso, IReadOnlyList<Inscripcion> inscripcionesActivas)
    {
        int inscritos = inscripcionesActivas.Count(i => i.CursoId == curso.Id);
        return inscritos >= curso.Capacidad
            ? $"El curso {curso.Nombre} no tiene cupo disponible (capacidad {curso.Capacidad})."
            : null;
    }
}

public sealed class NoDuplicadaRegla : IReglaInscripcion
{
    public string? Validar(Estudiante estudiante, Curso curso, IReadOnlyList<Inscripcion> inscripcionesActivas)
    {
        bool yaInscrito = inscripcionesActivas.Any(i => i.EstudianteId == estudiante.Id && i.CursoId == curso.Id);
        return yaInscrito
            ? $"{estudiante.NombreCompleto} ya está inscrito(a) en {curso.Nombre}."
            : null;
    }
}
