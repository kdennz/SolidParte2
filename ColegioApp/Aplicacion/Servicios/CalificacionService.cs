using ColegioApp.Dominio;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Servicios;

public sealed class CalificacionService : ICalificacionService
{
    private readonly IRepository<Calificacion> _calificaciones;
    private readonly ICalculadoraNota _calculadora;
    private readonly IEscalaCalificacion _escala;

    public CalificacionService(IRepository<Calificacion> calificaciones, ICalculadoraNota calculadora, IEscalaCalificacion escala)
    {
        _calificaciones = calificaciones;
        _calculadora = calculadora;
        _escala = escala;
    }

    public string NombreCalculadora => _calculadora.Nombre;

    public Resultado Registrar(Calificacion calificacion)
    {
        _calificaciones.Agregar(calificacion);
        return Resultado.Ok("Calificación registrada.");
    }

    public IReadOnlyList<Calificacion> ObtenerNotas(Guid estudianteId, Guid cursoId) =>
        _calificaciones.ObtenerTodos()
            .Where(c => c.EstudianteId == estudianteId && c.CursoId == cursoId)
            .OrderBy(c => c.Periodo)
            .ToList();

    public IReadOnlyList<LineaBoletin> GenerarBoletin(Guid estudianteId, Guid cursoId)
    {
        List<LineaBoletin> lineas = new List<LineaBoletin>();

        IEnumerable<IGrouping<Guid, Calificacion>> porAsignatura = ObtenerNotas(estudianteId, cursoId)
            .GroupBy(c => c.AsignaturaId);

        foreach (IGrouping<Guid, Calificacion> grupo in porAsignatura)
        {
            decimal promedio = _calculadora.Calcular(grupo.ToList());
            lineas.Add(new LineaBoletin(grupo.Key, promedio, _escala.Literal(promedio), _escala.Aprueba(promedio)));
        }

        return lineas;
    }
}
