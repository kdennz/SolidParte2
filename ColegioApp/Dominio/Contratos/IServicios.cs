using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Dominio.Contratos;

public interface IInscripcionService
{
    Resultado Inscribir(Guid estudianteId, Guid cursoId);
    IReadOnlyList<Inscripcion> ObtenerPorCurso(Guid cursoId);
}

public interface IHorarioService
{
    Resultado Programar(Horario horario);
    IReadOnlyList<Horario> ObtenerPorCurso(Guid cursoId);
}

public interface ICalificacionService
{
    string NombreCalculadora { get; }
    Resultado Registrar(Calificacion calificacion);
    IReadOnlyList<Calificacion> ObtenerNotas(Guid estudianteId, Guid cursoId);
    IReadOnlyList<LineaBoletin> GenerarBoletin(Guid estudianteId, Guid cursoId);
}

public interface IPagoService
{
    Resultado Generar(Guid estudianteId, ConceptoPago concepto, decimal monto, DateTime vencimiento);
    Resultado Cobrar(Guid pagoId, MetodoPago metodo, DateTime fechaPago);
    IReadOnlyList<Pago> ObtenerTodos();
}

public interface IFamiliaService
{
    Resultado Vincular(Guid estudianteId, Guid padreId);
}
