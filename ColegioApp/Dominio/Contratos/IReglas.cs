using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Dominio.Contratos;

/// <summary>OCP: cada regla de inscripción es una clase; agregar una regla no modifica el servicio.
/// Devuelve null si cumple, o el mensaje de error si no.</summary>
public interface IReglaInscripcion
{
    string? Validar(Estudiante estudiante, Curso curso, IReadOnlyList<Inscripcion> inscripcionesActivas);
}

/// <summary>OCP: cada tipo de conflicto de horario es una regla independiente.</summary>
public interface IReglaConflictoHorario
{
    string? Detectar(Horario nuevo, IReadOnlyList<Horario> existentes);
}
